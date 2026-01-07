using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000162 RID: 354
	[Serializable]
	public class NghiomCapphatCollection : ActiveList<NghiomCapphat, NghiomCapphatCollection>
	{
		// Token: 0x06003080 RID: 12416 RVA: 0x000B9DB8 File Offset: 0x000B7FB8
		public NghiomCapphatCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NghiomCapphat nghiomCapphat = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = nghiomCapphat.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(nghiomCapphat, null);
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
						base.Remove(nghiomCapphat);
						break;
					}
				}
			}
			return this;
		}
	}
}
