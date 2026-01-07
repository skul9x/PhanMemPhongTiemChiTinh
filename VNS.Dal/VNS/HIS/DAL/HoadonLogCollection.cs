using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200007A RID: 122
	[Serializable]
	public class HoadonLogCollection : ActiveList<HoadonLog, HoadonLogCollection>
	{
		// Token: 0x06000BBB RID: 3003 RVA: 0x00027278 File Offset: 0x00025478
		public HoadonLogCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				HoadonLog hoadonLog = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = hoadonLog.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(hoadonLog, null);
						Comparison comparison = where.Comparison;
						if (comparison == Comparison.Equals)
						{
							if (!value.Equals(where.ParameterValue))
							{
								flag = true;
							}
						}
					}
					if (flag)
					{
						base.Remove(hoadonLog);
						break;
					}
				}
			}
			return this;
		}
	}
}
