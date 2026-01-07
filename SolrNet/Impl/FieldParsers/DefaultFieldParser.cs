using System;
using System.Xml.Linq;

namespace SolrNet.Impl.FieldParsers
{
	// Token: 0x020000B4 RID: 180
	public class DefaultFieldParser : ISolrFieldParser
	{
		// Token: 0x060003DA RID: 986 RVA: 0x0000D758 File Offset: 0x0000B958
		public DefaultFieldParser()
		{
			this.parser = new AggregateFieldParser(new ISolrFieldParser[]
			{
				new NullableFieldParser(new IntFieldParser()),
				new NullableFieldParser(new FloatFieldParser()),
				new NullableFieldParser(new DoubleFieldParser()),
				new NullableFieldParser(new DateTimeFieldParser()),
				new NullableFieldParser(new DateTimeOffsetFieldParser()),
				new NullableFieldParser(new DecimalFieldParser()),
				new NullableFieldParser(new LongFieldParser()),
				new NullableFieldParser(new EnumFieldParser()),
				new NullableFieldParser(new GuidFieldParser()),
				new CollectionFieldParser(this),
				new MoneyFieldParser(),
				new LocationFieldParser(),
				new TypeConvertingFieldParser(),
				new InferringFieldParser(this)
			});
		}

		// Token: 0x060003DB RID: 987 RVA: 0x0000D828 File Offset: 0x0000BA28
		public bool CanHandleSolrType(string solrType)
		{
			return this.parser.CanHandleSolrType(solrType);
		}

		// Token: 0x060003DC RID: 988 RVA: 0x0000D848 File Offset: 0x0000BA48
		public bool CanHandleType(Type t)
		{
			return this.parser.CanHandleType(t);
		}

		// Token: 0x060003DD RID: 989 RVA: 0x0000D868 File Offset: 0x0000BA68
		public object Parse(XElement field, Type t)
		{
			return this.parser.Parse(field, t);
		}

		// Token: 0x0400018B RID: 395
		private readonly AggregateFieldParser parser;
	}
}
