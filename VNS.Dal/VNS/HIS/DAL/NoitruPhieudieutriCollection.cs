using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000102 RID: 258
	[Serializable]
	public class NoitruPhieudieutriCollection : ActiveList<NoitruPhieudieutri, NoitruPhieudieutriCollection>
	{
		// Token: 0x06002205 RID: 8709 RVA: 0x000818F0 File Offset: 0x0007FAF0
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
