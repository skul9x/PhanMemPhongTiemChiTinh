using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018F RID: 399
	[Serializable]
	public class SysTieudeCollection : ActiveList<SysTieude, SysTieudeCollection>
	{
		// Token: 0x06002FED RID: 12269 RVA: 0x000BEB68 File Offset: 0x000BCD68
		public SysTieudeCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				SysTieude sysTieude = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = sysTieude.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(sysTieude, null);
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
						base.Remove(sysTieude);
						break;
					}
				}
			}
			return this;
		}
	}
}
