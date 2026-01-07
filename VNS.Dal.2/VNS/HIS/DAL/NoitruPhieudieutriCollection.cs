using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200018A RID: 394
	[Serializable]
	public class NoitruPhieudieutriCollection : ActiveList<NoitruPhieudieutri, NoitruPhieudieutriCollection>
	{
		// Token: 0x06003590 RID: 13712 RVA: 0x000CC6A4 File Offset: 0x000CA8A4
		public NoitruPhieudieutriCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruPhieudieutri noitruPhieudieutri = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruPhieudieutri.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruPhieudieutri, null);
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
						base.Remove(noitruPhieudieutri);
						break;
					}
				}
			}
			return this;
		}
	}
}
