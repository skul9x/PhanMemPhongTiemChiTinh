using System;
using System.Collections;
using CrystalDecisions.ReportAppServer.ClientDoc;

namespace CrystalDecisions.CrystalReports.Engine
{
	// Token: 0x02000021 RID: 33
	internal class EngineObjectFactory : IDisposable
	{
		// Token: 0x060000DE RID: 222 RVA: 0x0000443B File Offset: 0x0000343B
		public EngineObjectFactory(ISCDReportClientDocument doc, ReportDocument reportDoc)
		{
			this.m_rasRptClientDoc = doc;
			this.m_reportDoc = reportDoc;
		}

		// Token: 0x060000DF RID: 223 RVA: 0x00004470 File Offset: 0x00003470
		~EngineObjectFactory()
		{
			this.Dispose();
		}

		// Token: 0x060000E0 RID: 224 RVA: 0x000044A4 File Offset: 0x000034A4
		internal static void DisposeHashTableValues(Hashtable table)
		{
			if (table != null && table.Count != 0)
			{
				ArrayList arrayList = new ArrayList();
				IEnumerator enumerator = table.Values.GetEnumerator();
				if (enumerator != null)
				{
					enumerator.Reset();
					while (enumerator.MoveNext())
					{
						object value = enumerator.Current;
						arrayList.Add(value);
					}
					for (int i = arrayList.Count - 1; i >= 0; i--)
					{
						object obj = arrayList[i];
						if (obj is Hashtable)
						{
							EngineObjectFactory.DisposeHashTableValues((Hashtable)obj);
						}
						else if (obj is IDisposable)
						{
							((IDisposable)obj).Dispose();
						}
					}
					table.Clear();
					arrayList.Clear();
				}
			}
		}

		// Token: 0x060000E1 RID: 225 RVA: 0x00004589 File Offset: 0x00003589
		public virtual void Dispose()
		{
			this.m_rasRptClientDoc = null;
			this.m_reportDoc = null;
			EngineObjectFactory.DisposeHashTableValues(this.m_RasObjectToEngineObjectMap);
			this.m_RasObjectToEngineObjectMap.Clear();
			GC.SuppressFinalize(this);
		}

		// Token: 0x17000079 RID: 121
		// (get) Token: 0x060000E2 RID: 226 RVA: 0x000045BC File Offset: 0x000035BC
		public ReportDocument ReportDocument
		{
			get
			{
				return this.m_reportDoc;
			}
		}

		// Token: 0x060000E3 RID: 227 RVA: 0x000045D4 File Offset: 0x000035D4
		internal EngineObjectBase GetEngineObject(Type engineObjectType)
		{
			return this.CreateEngineObject(null, engineObjectType);
		}

		// Token: 0x060000E4 RID: 228 RVA: 0x000045F0 File Offset: 0x000035F0
		internal EngineObjectBase GetEngineObject(Type engineObjectType, object rasObject)
		{
			EngineObjectBase engineObjectBase = this.LookupEngineObject(rasObject, engineObjectType);
			if (engineObjectBase == null)
			{
				engineObjectBase = this.CreateEngineObject(rasObject, engineObjectType);
				this.AddEngineObject(rasObject, engineObjectType, engineObjectBase);
			}
			return engineObjectBase;
		}

		// Token: 0x060000E5 RID: 229 RVA: 0x00004630 File Offset: 0x00003630
		internal void RemoveEngineObject(Type engineObjectType, object rasObject)
		{
			if (rasObject != null)
			{
				Hashtable hashtable = (Hashtable)this.m_RasObjectToEngineObjectMap[rasObject];
				if (hashtable != null)
				{
					hashtable.Remove(engineObjectType);
					if (hashtable.Count == 0)
					{
						this.m_RasObjectToEngineObjectMap.Remove(rasObject);
					}
				}
			}
		}

		// Token: 0x060000E6 RID: 230 RVA: 0x00004694 File Offset: 0x00003694
		private EngineObjectBase LookupEngineObject(object rasObject, Type engineObjectType)
		{
			Hashtable hashtable = (Hashtable)this.m_RasObjectToEngineObjectMap[rasObject];
			EngineObjectBase result;
			if (hashtable == null)
			{
				result = null;
			}
			else
			{
				EngineObjectBase engineObjectBase = (EngineObjectBase)hashtable[engineObjectType];
				if (engineObjectBase == null)
				{
					result = null;
				}
				else
				{
					result = engineObjectBase;
				}
			}
			return result;
		}

		// Token: 0x060000E7 RID: 231 RVA: 0x000046E8 File Offset: 0x000036E8
		private void AddEngineObject(object rasObject, Type engineObjectType, EngineObjectBase engineObject)
		{
			Hashtable hashtable = (Hashtable)this.m_RasObjectToEngineObjectMap[rasObject];
			if (hashtable == null)
			{
				hashtable = new Hashtable();
				this.m_RasObjectToEngineObjectMap[rasObject] = hashtable;
			}
			hashtable[engineObjectType] = engineObject;
		}

		// Token: 0x060000E8 RID: 232 RVA: 0x00004734 File Offset: 0x00003734
		internal EngineObjectBase CreateEngineObject(object rasObject, Type engineObjectType)
		{
			object obj = Activator.CreateInstance(engineObjectType, true);
			EngineObjectBase engineObjectBase = (EngineObjectBase)obj;
			engineObjectBase.Init(this, this.m_rasRptClientDoc, rasObject);
			return engineObjectBase;
		}

		// Token: 0x060000E9 RID: 233 RVA: 0x00004768 File Offset: 0x00003768
		internal void UpdateEngineObject(Type engineObjectType, object oldRASObject, object newRASObject)
		{
			EngineObjectBase engineObjectBase = this.LookupEngineObject(oldRASObject, engineObjectType);
			if (engineObjectBase == null)
			{
				throw new ArgumentException();
			}
			this.RemoveEngineObject(engineObjectType, oldRASObject);
			this.AddEngineObject(newRASObject, engineObjectType, engineObjectBase);
		}

		// Token: 0x060000EA RID: 234 RVA: 0x000047A4 File Offset: 0x000037A4
		internal void Clear()
		{
			this.m_RasObjectToEngineObjectMap.Clear();
		}

		// Token: 0x0400001F RID: 31
		private ISCDReportClientDocument m_rasRptClientDoc = null;

		// Token: 0x04000020 RID: 32
		private ReportDocument m_reportDoc = null;

		// Token: 0x04000021 RID: 33
		private Hashtable m_RasObjectToEngineObjectMap = new Hashtable();
	}
}
