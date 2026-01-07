using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020001D7 RID: 471
	[Serializable]
	public class SysConfigRadioCollection : ActiveList<SysConfigRadio, SysConfigRadioCollection>
	{
		// Token: 0x06003EA1 RID: 16033 RVA: 0x001074E8 File Offset: 0x001056E8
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
