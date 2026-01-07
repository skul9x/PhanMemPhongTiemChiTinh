using System;
using System.ComponentModel;
using DbLinq.Schema.Dbml;

namespace DbMetal.Generator.EntityInterface.Implementation
{
	// Token: 0x02000026 RID: 38
	public class INotifyPropertyChangedImplementation : InterfaceImplementation
	{
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x06000170 RID: 368 RVA: 0x0000C154 File Offset: 0x0000A354
		public override string InterfaceName
		{
			get
			{
				return typeof(INotifyPropertyChanged).Name;
			}
		}

		// Token: 0x06000171 RID: 369 RVA: 0x0000C178 File Offset: 0x0000A378
		public override void WriteHeader(CodeWriter writer, Table table, GenerationContext context)
		{
			using (writer.WriteRegion(string.Format("{0} handling", typeof(INotifyPropertyChanged).Name)))
			{
				writer.WriteEvent(SpecificationDefinition.Public, "PropertyChanged", typeof(PropertyChangedEventHandler).Name);
				writer.WriteLine();
				using (writer.WriteMethod(SpecificationDefinition.Protected | SpecificationDefinition.Virtual, "OnPropertyChanged", null, new ParameterDefinition[]
				{
					new ParameterDefinition
					{
						Name = "propertyName",
						Type = typeof(string)
					}
				}))
				{
					using (writer.WriteIf(writer.GetDifferentExpression("PropertyChanged", writer.GetNullExpression())))
					{
						writer.WriteLine(writer.GetStatement(writer.GetMethodCallExpression("PropertyChanged", new string[]
						{
							writer.GetThisExpression(),
							writer.GetNewExpression(writer.GetMethodCallExpression(typeof(PropertyChangedEventArgs).Name, new string[]
							{
								"propertyName"
							}))
						})));
					}
				}
			}
		}

		// Token: 0x06000172 RID: 370 RVA: 0x0000C314 File Offset: 0x0000A514
		public override void WritePropertyAfterSet(CodeWriter writer, Column property, GenerationContext context)
		{
			writer.WriteLine(writer.GetStatement(writer.GetMethodCallExpression("OnPropertyChanged", new string[]
			{
				writer.GetLiteralValue(property.Member)
			})));
		}

		// Token: 0x04000071 RID: 113
		private const string sendPropertyChangedMethod = "OnPropertyChanged";
	}
}
