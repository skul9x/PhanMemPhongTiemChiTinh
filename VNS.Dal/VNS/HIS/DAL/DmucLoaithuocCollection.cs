using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200004E RID: 78
	[Serializable]
	public class DmucLoaithuocCollection : ActiveList<DmucLoaithuoc, DmucLoaithuocCollection>
	{
		// Token: 0x0600078A RID: 1930 RVA: 0x0001A234 File Offset: 0x00018434
		public DmucLoaithuocCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				DmucLoaithuoc dmucLoaithuoc = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = dmucLoaithuoc.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(dmucLoaithuoc, null);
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
						base.Remove(dmucLoaithuoc);
						break;
					}
				}
			}
			return this;
		}
	}
}
