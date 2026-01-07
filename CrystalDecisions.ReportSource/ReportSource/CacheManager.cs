using System;
using System.Web;
using System.Web.Caching;
using CrystalDecisions.CrystalReports.Engine;

namespace CrystalDecisions.ReportSource
{
	// Token: 0x02000011 RID: 17
	internal class CacheManager
	{
		// Token: 0x060000A2 RID: 162 RVA: 0x00005260 File Offset: 0x00004260
		public static object LoadFromCache(object objKeyInfo)
		{
			object obj = null;
			string text = CacheManager.MakeCacheKey(objKeyInfo);
			object result;
			if (text == null || text.Length == 0)
			{
				result = null;
			}
			else
			{
				Cache cache = HttpRuntime.Cache;
				if (cache == null)
				{
					result = null;
				}
				else
				{
					lock (CacheManager.sm_RptUseLock)
					{
						obj = cache[text];
						ReportDocument reportDocument = obj as ReportDocument;
						if (reportDocument != null)
						{
							reportDocument.IncUseCount();
						}
					}
					result = obj;
				}
			}
			return result;
		}

		// Token: 0x060000A3 RID: 163 RVA: 0x00005304 File Offset: 0x00004304
		public static void StoreInCache(object objKeyInfo, object objToCache, TimeSpan cacheTimeOut)
		{
			string text = CacheManager.MakeCacheKey(objKeyInfo);
			if (text != null)
			{
				if (objToCache != null)
				{
					Cache cache = HttpRuntime.Cache;
					if (cache != null)
					{
						ReportDocument reportDocument = objToCache as ReportDocument;
						if (reportDocument != null)
						{
							reportDocument.IncUseCount();
						}
						cache.Insert(text, objToCache, null, DateTime.MaxValue, cacheTimeOut, CacheItemPriority.High, CacheManager.GetItemRemovedHandler());
					}
				}
			}
		}

		// Token: 0x060000A4 RID: 164 RVA: 0x00005374 File Offset: 0x00004374
		protected static string MakeCacheKey(object objKeyInfo)
		{
			string result;
			if (objKeyInfo is string)
			{
				string text = (string)objKeyInfo;
				result = text;
			}
			else
			{
				result = null;
			}
			return result;
		}

		// Token: 0x060000A5 RID: 165 RVA: 0x000053AC File Offset: 0x000043AC
		protected static CacheItemRemovedCallback GetItemRemovedHandler()
		{
			if (CacheManager.sm_itemRemovedHandler == null)
			{
				CacheManager.sm_itemRemovedHandler = new CacheItemRemovedCallback(CacheManager.OnCacheItemRemoved);
			}
			return CacheManager.sm_itemRemovedHandler;
		}

		// Token: 0x060000A6 RID: 166 RVA: 0x000053E8 File Offset: 0x000043E8
		protected static void OnCacheItemRemoved(string sKey, object val, CacheItemRemovedReason reason)
		{
			if (val != null && val is ReportDocument)
			{
				ReportDocument reportDocument = (ReportDocument)val;
				lock (CacheManager.sm_RptUseLock)
				{
					reportDocument.DecUseCount();
				}
			}
		}

		// Token: 0x0400003B RID: 59
		protected static object sm_RptUseLock = new object();

		// Token: 0x0400003C RID: 60
		protected static CacheItemRemovedCallback sm_itemRemovedHandler = null;
	}
}
