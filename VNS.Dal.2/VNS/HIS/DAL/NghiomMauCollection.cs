using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200016A RID: 362
	[Serializable]
	public class NghiomMauCollection : ActiveList<NghiomMau, NghiomMauCollection>
	{
		// Token: 0x0600317C RID: 12668 RVA: 0x000BD69C File Offset: 0x000BB89C
		public NghiomMauCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NghiomMau nghiomMau = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = nghiomMau.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(nghiomMau, null);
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
						base.Remove(nghiomMau);
						break;
					}
				}
			}
			return this;
		}
	}
}
