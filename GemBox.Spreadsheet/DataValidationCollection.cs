using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Globalization;
using System.Runtime.CompilerServices;
using System.Xml;

namespace GemBox.Spreadsheet
{
	// Token: 0x02000162 RID: 354
	public sealed class DataValidationCollection : Collection<DataValidation>
	{
		// Token: 0x06000B67 RID: 2919 RVA: 0x000446C3 File Offset: 0x000436C3
		internal DataValidationCollection(int A_0) : base(new List<DataValidation>(A_0))
		{
		}

		// Token: 0x06000B68 RID: 2920 RVA: 0x000446D1 File Offset: 0x000436D1
		internal DataValidationCollection()
		{
		}

		// Token: 0x06000B69 RID: 2921 RVA: 0x000446DC File Offset: 0x000436DC
		internal DataValidationCollection(DataValidationCollection A_0, ExcelWorksheet A_1)
		{
			this.a = A_0.a;
			this.b = A_0.b;
			this.c = A_0.c;
			foreach (DataValidation a_ in A_0)
			{
				base.Add(new DataValidation(a_, A_1));
			}
		}

		// Token: 0x06000B6A RID: 2922 RVA: 0x00044754 File Offset: 0x00043754
		internal bool a()
		{
			List<DataValidation> list = (List<DataValidation>)base.Items;
			if (DataValidationCollection.d == null)
			{
				DataValidationCollection.d = new Predicate<DataValidation>(DataValidationCollection.a);
			}
			return list.TrueForAll(DataValidationCollection.d);
		}

		// Token: 0x06000B6B RID: 2923 RVA: 0x00044783 File Offset: 0x00043783
		protected override void InsertItem(int index, DataValidation item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.InsertItem(index, item);
		}

		// Token: 0x06000B6C RID: 2924 RVA: 0x0004479B File Offset: 0x0004379B
		protected override void SetItem(int index, DataValidation item)
		{
			if (item == null)
			{
				throw new ArgumentNullException("item");
			}
			base.SetItem(index, item);
		}

		// Token: 0x06000B6D RID: 2925 RVA: 0x000447B3 File Offset: 0x000437B3
		[CompilerGenerated]
		private static bool a(DataValidation A_0)
		{
			return A_0.CellRanges.Count == 0;
		}

		// Token: 0x040007CD RID: 1997
		private bool a;

		// Token: 0x040007CE RID: 1998
		private uint? b;

		// Token: 0x040007CF RID: 1999
		private uint? c;

		// Token: 0x040007D0 RID: 2000
		[CompilerGenerated]
		private static Predicate<DataValidation> d;

		// Token: 0x02000164 RID: 356
		internal static class a
		{
			// Token: 0x06000B94 RID: 2964 RVA: 0x00044BCC File Offset: 0x00043BCC
			public static DataValidationCollection a(XmlReader A_0, ExcelWorksheet A_1, bool A_2)
			{
				uint? num = cj.d(A_0, "count");
				DataValidationCollection dataValidationCollection = (num != null) ? new DataValidationCollection((int)num.Value) : new DataValidationCollection();
				dataValidationCollection.a = cj.a(A_0, "disablePrompts", false);
				dataValidationCollection.b = cj.d(A_0, "xWindow");
				dataValidationCollection.c = cj.d(A_0, "yWindow");
				if (!A_0.IsEmptyElement)
				{
					while (A_0.Read() && (!(A_0.LocalName == "dataValidations") || A_0.NodeType != XmlNodeType.EndElement))
					{
						if (A_0.LocalName == "dataValidation" && A_0.NodeType == XmlNodeType.Element)
						{
							dataValidationCollection.Add(DataValidation.a.a(A_0, A_1, A_2));
						}
					}
				}
				return dataValidationCollection;
			}

			// Token: 0x06000B95 RID: 2965 RVA: 0x00044C90 File Offset: 0x00043C90
			public static void a(XmlWriter A_0, DataValidationCollection A_1, bool A_2)
			{
				A_0.WriteStartElement("dataValidations");
				A_0.WriteAttributeString("count", A_1.Count.ToString(CultureInfo.InvariantCulture));
				if (A_1.a)
				{
					A_0.WriteAttributeString("disablePrompts", cj.a(A_1.a));
				}
				if (A_1.b != null)
				{
					A_0.WriteAttributeString("xWindow", A_1.b.Value.ToString(CultureInfo.InvariantCulture));
				}
				if (A_1.c != null)
				{
					A_0.WriteAttributeString("yWindow", (A_1.c != null).ToString(CultureInfo.InvariantCulture));
				}
				foreach (DataValidation dataValidation in A_1)
				{
					if (dataValidation.CellRanges.Count > 0)
					{
						DataValidation.a.a(A_0, dataValidation, A_2);
					}
				}
				A_0.WriteEndElement();
			}
		}
	}
}
