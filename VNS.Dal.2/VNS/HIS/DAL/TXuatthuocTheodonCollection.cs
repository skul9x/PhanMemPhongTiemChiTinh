using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200029B RID: 667
	[Serializable]
	public class TXuatthuocTheodonCollection : ActiveList<TXuatthuocTheodon, TXuatthuocTheodonCollection>
	{
		// Token: 0x0600525B RID: 21083 RVA: 0x00146FCC File Offset: 0x001451CC
		public TXuatthuocTheodonCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TXuatthuocTheodon txuatthuocTheodon = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = txuatthuocTheodon.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(txuatthuocTheodon, null);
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
						base.Remove(txuatthuocTheodon);
						break;
					}
				}
			}
			return this;
		}
	}
}
