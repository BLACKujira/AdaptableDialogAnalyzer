using System;

namespace AdaptableDialogAnalyzer.Server
{
    public class ServerFunction
    {
        public string name;
        public string description;
        public Func<string, string> getResponse;
    }
}