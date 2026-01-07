using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000273 RID: 627
	[Serializable]
	public class TPhieutrathuocthuaCollection : ActiveList<TPhieutrathuocthua, TPhieutrathuocthuaCollection>
	{
		// Token: 0x06004D91 RID: 19857 RVA: 0x00135DF0 File Offset: 0x00133FF0
		public TPhieutrathuocthuaCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TPhieutrathuocthua tphieutrathuocthua = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tphieutrathuocthua.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tphieutrathuocthua, null);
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
						base.Remove(tphieutrathuocthua);
						break;
					}
				}
			}
			return this;
		}
	}
}
