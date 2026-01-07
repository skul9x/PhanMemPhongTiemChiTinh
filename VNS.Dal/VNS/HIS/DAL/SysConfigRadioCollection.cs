using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014F RID: 335
	[Serializable]
	public class SysConfigRadioCollection : ActiveList<SysConfigRadio, SysConfigRadioCollection>
	{
		// Token: 0x06002A89 RID: 10889 RVA: 0x000AF940 File Offset: 0x000ADB40
		public SysConfigRadioCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysConfigRadio sysConfigRadio = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysConfigRadio.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysConfigRadio, null);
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
						base.Remove(sysConfigRadio);
						break;
					}
				}
			}
			return this;
		}
	}
}
