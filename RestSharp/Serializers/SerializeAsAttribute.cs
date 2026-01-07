using System;
using System.Globalization;
using RestSharp.Extensions;

namespace RestSharp.Serializers
{
	// Token: 0x0200004E RID: 78
	[AttributeUsage(AttributeTargets.Class | AttributeTargets.Property, Inherited = false)]
	public sealed class SerializeAsAttribute : Attribute
	{
		// Token: 0x060004AC RID: 1196 RVA: 0x0000D09E File Offset: 0x0000B29E
		public SerializeAsAttribute()
		{
			this.NameStyle = NameStyle.AsIs;
			this.Index = int.MaxValue;
			this.Culture = CultureInfo.InvariantCulture;
		}

		// Token: 0x17000145 RID: 325
		// (get) Token: 0x060004AD RID: 1197 RVA: 0x0000D0C3 File Offset: 0x0000B2C3
		// (set) Token: 0x060004AE RID: 1198 RVA: 0x0000D0CB File Offset: 0x0000B2CB
		public string Name { get; set; }

		// Token: 0x17000146 RID: 326
		// (get) Token: 0x060004AF RID: 1199 RVA: 0x0000D0D4 File Offset: 0x0000B2D4
		// (set) Token: 0x060004B0 RID: 1200 RVA: 0x0000D0DC File Offset: 0x0000B2DC
		public bool Attribute { get; set; }

		// Token: 0x17000147 RID: 327
		// (get) Token: 0x060004B1 RID: 1201 RVA: 0x0000D0E5 File Offset: 0x0000B2E5
		// (set) Token: 0x060004B2 RID: 1202 RVA: 0x0000D0ED File Offset: 0x0000B2ED
		public CultureInfo Culture { get; set; }

		// Token: 0x17000148 RID: 328
		// (get) Token: 0x060004B3 RID: 1203 RVA: 0x0000D0F6 File Offset: 0x0000B2F6
		// (set) Token: 0x060004B4 RID: 1204 RVA: 0x0000D0FE File Offset: 0x0000B2FE
		public NameStyle NameStyle { get; set; }

		// Token: 0x17000149 RID: 329
		// (get) Token: 0x060004B5 RID: 1205 RVA: 0x0000D107 File Offset: 0x0000B307
		// (set) Token: 0x060004B6 RID: 1206 RVA: 0x0000D10F File Offset: 0x0000B30F
		public int Index { get; set; }

		// Token: 0x060004B7 RID: 1207 RVA: 0x0000D118 File Offset: 0x0000B318
		public string TransformName(string input)
		{
			string text = this.Name ?? input;
			switch (this.NameStyle)
			{
			case NameStyle.CamelCase:
				return text.ToCamelCase(this.Culture);
			case NameStyle.LowerCase:
				return text.ToLower();
			case NameStyle.PascalCase:
				return text.ToPascalCase(this.Culture);
			default:
				return input;
			}
		}
	}
}
