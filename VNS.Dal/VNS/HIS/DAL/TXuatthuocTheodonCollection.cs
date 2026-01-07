using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x02000203 RID: 515
	[Serializable]
	public class TXuatthuocTheodonCollection : ActiveList<TXuatthuocTheodon, TXuatthuocTheodonCollection>
	{
		// Token: 0x06003CFB RID: 15611 RVA: 0x000EBD70 File Offset: 0x000E9F70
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
