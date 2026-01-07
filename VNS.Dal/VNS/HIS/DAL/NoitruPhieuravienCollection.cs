using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200010A RID: 266
	[Serializable]
	public class NoitruPhieuravienCollection : ActiveList<NoitruPhieuravien, NoitruPhieuravienCollection>
	{
		// Token: 0x060022E6 RID: 8934 RVA: 0x000848D4 File Offset: 0x00082AD4
		public NoitruPhieuravienCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruPhieuravien noitruPhieuravien = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruPhieuravien.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruPhieuravien, null);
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
						base.Remove(noitruPhieuravien);
						break;
					}
				}
			}
			return this;
		}
	}
}
