using System;
using System.Collections.Generic;
using System.IO;
using System.Net;
using System.Text;
using System.Threading;
using UnityEngine;

namespace AdaptableDialogAnalyzer.Server
{
    public class RuntimeServer : MonoBehaviour
    {
        public static RuntimeServer instance;
        public static RuntimeServer Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = FindObjectOfType<RuntimeServer>();
                }
                return instance;
            }
        }

        [SerializeField] int port = 18080;

        readonly Dictionary<string, ServerFunction> functions = new Dictionary<string, ServerFunction>();
        HttpListener listener;
        Thread acceptThread;
        volatile bool running;
        SynchronizationContext mainThread;

        [Serializable] class FunctionInfo { public string name; public string description; }
        [Serializable] class FunctionList { public FunctionInfo[] functions; }
        [Serializable] class CallRequest { public string name; public string input; }
        [Serializable] class ErrorResponse { public string error; }

        void Awake()
        {
            instance = this;
            mainThread = SynchronizationContext.Current;
        }

        void OnEnable() { StartServer(); }
        void OnDisable() { StopServer(); }

        public void Register(ServerFunction function)
        {
            functions[function.name] = function;
        }

        void StartServer()
        {
            if (running) return;
            try
            {
                listener = new HttpListener();
                listener.Prefixes.Add("http://localhost:" + port + "/");
                listener.Start();
            }
            catch (Exception e)
            {
                Debug.LogError("RuntimeServer 启动失败: " + e.Message);
                listener = null;
                return;
            }
            running = true;
            acceptThread = new Thread(AcceptLoop) { IsBackground = true };
            acceptThread.Start();
            Debug.Log("RuntimeServer 已启动: http://localhost:" + port + "/");
        }

        void StopServer()
        {
            running = false;
            if (listener != null)
            {
                try { listener.Stop(); } catch { }
                try { listener.Close(); } catch { }
                listener = null;
            }
            if (acceptThread != null && acceptThread.IsAlive) acceptThread.Join(500);
            acceptThread = null;
        }

        void AcceptLoop()
        {
            while (running)
            {
                HttpListenerContext context;
                try { context = listener.GetContext(); }
                catch { break; }
                ThreadPool.QueueUserWorkItem(_ => Handle(context));
            }
        }

        void Handle(HttpListenerContext context)
        {
            try
            {
                string body = "";
                if (context.Request.HttpMethod == "POST")
                {
                    using (var reader = new StreamReader(
                        context.Request.InputStream,
                        context.Request.ContentEncoding ?? Encoding.UTF8))
                        body = reader.ReadToEnd();
                }

                string path = context.Request.Url.AbsolutePath;
                string result = "";
                int status = 200;

                using (var done = new ManualResetEventSlim(false))
                {
                    mainThread.Post(_ =>
                    {
                        try
                        {
                            result = Dispatch(path, body, out status);
                        }
                        catch (Exception e)
                        {
                            status = 500;
                            result = JsonUtility.ToJson(new ErrorResponse { error = e.Message });
                        }
                        finally { done.Set(); }
                    }, null);

                    if (!done.Wait(10000))
                    {
                        Respond(context, 504, "{\"error\":\"timeout\"}");
                        return;
                    }
                }
                Respond(context, status, result);
            }
            catch
            {
                Respond(context, 500, "{\"error\":\"internal error\"}");
            }
        }

        string Dispatch(string path, string body, out int status)
        {
            if (path == "/functions")
            {
                var list = new FunctionInfo[functions.Count];
                int i = 0;
                foreach (var f in functions.Values)
                    list[i++] = new FunctionInfo { name = f.name, description = f.description };
                status = 200;
                return JsonUtility.ToJson(new FunctionList { functions = list });
            }

            if (path == "/call")
            {
                var request = JsonUtility.FromJson<CallRequest>(body);
                if (request == null || string.IsNullOrEmpty(request.name) ||
                    !functions.TryGetValue(request.name, out var function))
                {
                    status = 404;
                    return "{\"error\":\"unknown function\"}";
                }
                status = 200;
                return function.getResponse(request.input);
            }

            status = 404;
            return "{\"error\":\"not found\"}";
        }

        static void Respond(HttpListenerContext context, int status, string text)
        {
            try
            {
                byte[] bytes = Encoding.UTF8.GetBytes(text ?? "");
                context.Response.StatusCode = status;
                context.Response.ContentType = "application/json; charset=utf-8";
                context.Response.ContentLength64 = bytes.Length;
                context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                context.Response.OutputStream.Close();
            }
            catch { }
        }
    }
}