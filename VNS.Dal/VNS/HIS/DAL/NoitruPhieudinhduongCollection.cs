using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000106 RID: 262
	[Serializable]
	public class NoitruPhieudinhduongCollection : ActiveList<NoitruPhieudinhduong, NoitruPhieudinhduongCollection>
	{
		// Token: 0x06002292 RID: 8850 RVA: 0x00083A74 File Offset: 0x00081C74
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
