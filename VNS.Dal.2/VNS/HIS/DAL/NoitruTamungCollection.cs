using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200019A RID: 410
	[Serializable]
	public class NoitruTamungCollection : ActiveList<NoitruTamung, NoitruTamungCollection>
	{
		// Token: 0x06003776 RID: 14198 RVA: 0x000D3280 File Offset: 0x000D1480
		public NoitruTamungCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				NoitruTamung noitruTamung = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = noitruTamung.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(noitruTamung, null);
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
						base.Remove(noitruTamung);
						break;
					}
				}
			}
			return this;
		}
	}
}
