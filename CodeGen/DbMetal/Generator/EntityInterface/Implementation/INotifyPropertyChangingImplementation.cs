using System;
using System.ComponentModel;
using DbLinq.Schema.Dbml;

namespace DbMetal.Generator.EntityInterface.Implementation
{
	// Token: 0x02000005 RID: 5
	public class INotifyPropertyChangingImplementation : InterfaceImplementation
	{
		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000B RID: 11 RVA: 0x000020CC File Offset: 0x000002CC
		public override string InterfaceName
		{
			get
			{
				return typeof(INotifyPropertyChanging).Name;
			}
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000020F0 File Offset: 0x000002F0
		public override void WriteHeader(CodeWriter writer, Table table, GenerationContext context)
		{
			using (writer.WriteRegion(string.Format("{0} handling", typeof(INotifyPropertyChanging).Name)))
			{
				writer.WriteEvent(SpecificationDefinition.Public, "PropertyChanging", typeof(PropertyChangingEventHandler).Name);
				writer.WriteLine();
				writer.WriteField(SpecificationDefinition.Private | SpecificationDefinition.Static, writer.GetAssignmentExpression("emptyChangingEventArgs", writer.GetNewExpression(writer.GetMethodCallExpression(typeof(PropertyChangingEventArgs).Name, new string[]
				{
					"\"\""
				}))), typeof(PropertyChangingEventArgs).Name);
				using (writer.WriteMethod(SpecificationDefinition.Protected | SpecificationDefinition.Virtual, "OnPropertyChanging", null, new ParameterDefinition[0]))
				{
					using (writer.WriteIf(writer.GetDifferentExpression("PropertyChanging", writer.GetNullExpression())))
					{
						writer.WriteLine(writer.GetStatement(writer.GetMethodCallExpression("PropertyChanging", new string[]
						{
							writer.GetThisExpression(),
							"emptyChangingEventArgs"
						})));
					}
				}
			}
		}

		// Token: 0x0600000D RID: 13 RVA: 0x00002284 File Offset: 0x00000484
		public override void WritePropertyBeforeSet(CodeWriter writer, Column property, GenerationContext context)
		{
			writer.WriteLine(writer.GetStatement(writer.GetMethodCallExpression("OnPropertyChanging", new string[0])));
		}

		// Token: 0x04000001 RID: 1
		private const string sendPropertyChangingMethod = "OnPropertyChanging";
	}
}
