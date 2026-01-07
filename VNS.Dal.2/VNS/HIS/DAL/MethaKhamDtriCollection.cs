using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200015A RID: 346
	[Serializable]
	public class MethaKhamDtriCollection : ActiveList<MethaKhamDtri, MethaKhamDtriCollection>
	{
		// Token: 0x06002F0E RID: 12046 RVA: 0x000B3D38 File Offset: 0x000B1F38
		public MethaKhamDtriCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				MethaKhamDtri methaKhamDtri = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = methaKhamDtri.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(methaKhamDtri, null);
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
						base.Remove(methaKhamDtri);
						break;
					}
				}
			}
			return this;
		}
	}
}
