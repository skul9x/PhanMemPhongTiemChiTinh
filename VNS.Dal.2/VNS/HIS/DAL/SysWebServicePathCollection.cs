using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000237 RID: 567
	[Serializable]
	public class SysWebServicePathCollection : ActiveList<SysWebServicePath, SysWebServicePathCollection>
	{
		// Token: 0x060046CE RID: 18126 RVA: 0x0011E800 File Offset: 0x0011CA00
		public SysWebServicePathCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysWebServicePath sysWebServicePath = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysWebServicePath.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysWebServicePath, null);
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
						base.Remove(sysWebServicePath);
						break;
					}
				}
			}
			return this;
		}
	}
}
