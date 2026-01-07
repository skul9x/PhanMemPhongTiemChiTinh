using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x020000D2 RID: 210
	[Serializable]
	public class KcbPhieuthuCollection : ActiveList<KcbPhieuthu, KcbPhieuthuCollection>
	{
		// Token: 0x06001B89 RID: 7049 RVA: 0x0006915C File Offset: 0x0006735C
		public KcbPhieuthuCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				KcbPhieuthu kcbPhieuthu = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = kcbPhieuthu.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(kcbPhieuthu, null);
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
						base.Remove(kcbPhieuthu);
						break;
					}
				}
			}
			return this;
		}
	}
}
