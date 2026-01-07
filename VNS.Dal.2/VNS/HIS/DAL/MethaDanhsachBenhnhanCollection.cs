using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200014E RID: 334
	[Serializable]
	public class MethaDanhsachBenhnhanCollection : ActiveList<MethaDanhsachBenhnhan, MethaDanhsachBenhnhanCollection>
	{
		// Token: 0x06002CE6 RID: 11494 RVA: 0x000AAD6C File Offset: 0x000A8F6C
		public MethaDanhsachBenhnhanCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				MethaDanhsachBenhnhan methaDanhsachBenhnhan = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = methaDanhsachBenhnhan.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(methaDanhsachBenhnhan, null);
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
						base.Remove(methaDanhsachBenhnhan);
						break;
					}
				}
			}
			return this;
		}
	}
}
