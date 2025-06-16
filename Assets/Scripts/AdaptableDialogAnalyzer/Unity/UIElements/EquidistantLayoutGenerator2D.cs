using System;
using System.Collections.Generic;
using UnityEngine;

namespace AdaptableDialogAnalyzer.UIElements
{
    /// <summary>
    /// 生成等间隔的网格布局
    /// </summary>
    public class EquidistantLayoutGenerator2D : MonoBehaviour
    {
        public List<GameObject> items = new List<GameObject>();
        [Header("Components")]
        public RectTransform scorllContent;
        [Header("Prefab")]
        public GameObject itemPrefab;
        [Header("Settings")]
        public int numberPerLine;
        public float distanceX;
        public float distanceY;
        public Vector2 topLeftMargin; // 自定义左上边距

        public void Generate(int count, Action<GameObject, int> initialize)
        {
            scorllContent.sizeDelta = new Vector2(
                scorllContent.sizeDelta.x,
                distanceY * ((count / numberPerLine) + ((count % numberPerLine) == 0 ? 0 : 1)));

            for (int i = 0; i < count; i++)
            {
                int id = i;

                GameObject gobj = Instantiate(itemPrefab, scorllContent);

                initialize(gobj, id);

                gobj.GetComponent<RectTransform>().anchoredPosition = new Vector2(
                    topLeftMargin.x + distanceX * (id % numberPerLine),
                    -topLeftMargin.y - distanceY * (id / numberPerLine));

                items.Add(gobj);
            }
        }

        /// <summary>
        /// 添加一个新的 item 到网格末尾
        /// </summary>
        /// <param name="initialize">用于初始化该 item 的委托</param>
        public void AddItem(GameObject itemPrefab, Action<GameObject, int> initialize)
        {
            int id = items.Count;

            GameObject gobj = Instantiate(itemPrefab, scorllContent);

            initialize(gobj, id);

            gobj.GetComponent<RectTransform>().anchoredPosition = new Vector2(
                topLeftMargin.x + distanceX * (id % numberPerLine),
                -topLeftMargin.y - distanceY * (id / numberPerLine));

            items.Add(gobj);

            // 计算新高度
            int newLineCount = (items.Count / numberPerLine) + ((items.Count % numberPerLine == 0) ? 0 : 1);
            float newHeight = distanceY * newLineCount;

            // 更新容器高度
            if (scorllContent.sizeDelta.y < newHeight)
            {
                scorllContent.sizeDelta = new Vector2(scorllContent.sizeDelta.x, newHeight);
            }
        }

        /// <summary>
        /// 添加一个新的 item 到网格末尾
        /// </summary>
        /// <param name="initialize">用于初始化该 item 的委托</param>
        public void AddItem(Action<GameObject, int> initialize)
        {
            AddItem(itemPrefab, initialize);
        }

        /// <summary>
        /// 重新排列当前所有 items
        /// </summary>
        public void RearrangeItems()
        {
            for (int i = 0; i < items.Count; i++)
            {
                RectTransform rt = items[i].GetComponent<RectTransform>();
                rt.anchoredPosition = new Vector2(
                    topLeftMargin.x + distanceX * (i % numberPerLine),
                    -topLeftMargin.y - distanceY * (i / numberPerLine));
            }

            // 更新容器高度
            int newLineCount = (items.Count / numberPerLine) + ((items.Count % numberPerLine == 0) ? 0 : 1);
            float newHeight = distanceY * newLineCount;

            scorllContent.sizeDelta = new Vector2(scorllContent.sizeDelta.x, newHeight);
        }

        /// <summary>
        /// 移除一个 item 并重新排列
        /// </summary>
        /// <param name="item">要移除的 GameObject</param>
        public void RemoveItem(GameObject item)
        {
            if (items.Contains(item))
            {
                items.Remove(item);
                Destroy(item);
                RearrangeItems();
            }
            else
            {
                Debug.Log($"{item} 不存在列表中");
            }
        }


        public void RemoveLastItem()
        {
            items.RemoveAt(items.Count - 1);
        }

        public void ClearItems()
        {
            foreach (var gobj in items)
            {
                Destroy(gobj.gameObject);
            }
            items = new List<GameObject>();
        }
    }
}