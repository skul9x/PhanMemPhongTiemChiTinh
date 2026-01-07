using System;
using System.Reflection;
using SubSonic;

namespace VNS.HIS.DAL
{
	// Token: 0x0200028B RID: 651
	[Serializable]
	public class TThuocCapphatChitietCollection : ActiveList<TThuocCapphatChitiet, TThuocCapphatChitietCollection>
	{
		// Token: 0x06005098 RID: 20632 RVA: 0x00140F7C File Offset: 0x0013F17C
		public TThuocCapphatChitietCollection Filter()
		{
			for (int i = base.Count - 1; i > -1; i--)
			{
				TThuocCapphatChitiet tthuocCapphatChitiet = base[i];
				foreach (Where where in this.wheres)
				{
					bool flag = false;
					PropertyInfo property = tthuocCapphatChitiet.GetType().GetProperty(where.ColumnName);
					if (property.CanRead)
					{
						object value = property.GetValue(tthuocCapphatChitiet, null);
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
						base.Remove(tthuocCapphatChitiet);
						break;
					}
				}
			}
			return this;
		}
	}
}
