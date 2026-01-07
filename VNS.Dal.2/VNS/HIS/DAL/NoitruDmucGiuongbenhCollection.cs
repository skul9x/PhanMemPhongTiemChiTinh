using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200017A RID: 378
	[Serializable]
	public class NoitruDmucGiuongbenhCollection : ActiveList<NoitruDmucGiuongbenh, NoitruDmucGiuongbenhCollection>
	{
		// Token: 0x0600331D RID: 13085 RVA: 0x000C2B50 File Offset: 0x000C0D50
		public NoitruDmucGiuongbenhCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruDmucGiuongbenh noitruDmucGiuongbenh = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruDmucGiuongbenh.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruDmucGiuongbenh, null);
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
						base.Remove(noitruDmucGiuongbenh);
						break;
					}
				}
			}
			return this;
		}
	}
}
