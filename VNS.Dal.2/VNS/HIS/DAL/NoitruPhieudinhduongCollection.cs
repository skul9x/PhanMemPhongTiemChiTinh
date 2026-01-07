using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018E RID: 398
	[Serializable]
	public class NoitruPhieudinhduongCollection : ActiveList<NoitruPhieudinhduong, NoitruPhieudinhduongCollection>
	{
		// Token: 0x0600361D RID: 13853 RVA: 0x000CE828 File Offset: 0x000CCA28
		public NoitruPhieudinhduongCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruPhieudinhduong noitruPhieudinhduong = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruPhieudinhduong.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruPhieudinhduong, null);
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
						base.Remove(noitruPhieudinhduong);
						break;
					}
				}
			}
			return this;
		}
	}
}
