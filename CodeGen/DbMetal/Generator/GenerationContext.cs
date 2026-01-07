using System;
using System.Collections.Generic;
using DbLinq.Schema.Dbml;
using DbLinq.Vendor;
using DbMetal.Generator.EntityInterface;
using DbMetal.Generator.EntityInterface.Implementation;
using DbMetal.Utility;

namespace DbMetal.Generator
{
	// Token: 0x02000028 RID: 40
	public class GenerationContext
	{
		// Token: 0x17000052 RID: 82
		public string this[string key]
		{
			get
			{
				return this.Variables[key];
			}
			set
			{
				this.Variables[key] = value;
			}
		}

		// Token: 0x06000179 RID: 377 RVA: 0x0000C56C File Offset: 0x0000A76C
		public GenerationContext(Parameters parameters, ISchemaLoader schemaLoader)
		{
			this.Parameters = parameters;
			this.Variables = new Dictionary<string, string>();
			this.SchemaLoader = schemaLoader;
			this.ExtendedTypes = new Dictionary<Column, GenerationContext.ExtendedTypeAndName>();
			this.AllImplementations.Add(new IModifiedImplementation());
			this.AllImplementations.Add(new INotifyPropertyChangingImplementation());
			this.AllImplementations.Add(new INotifyPropertyChangedImplementation());
		}

		// Token: 0x0600017A RID: 378 RVA: 0x0000C5E4 File Offset: 0x0000A7E4
		private GenerationContext(GenerationContext original)
		{
			this.Parameters = original.Parameters;
			this.Variables = new Dictionary<string, string>(original.Variables);
			this.SchemaLoader = original.SchemaLoader;
			this.ExtendedTypes = new Dictionary<Column, GenerationContext.ExtendedTypeAndName>(original.ExtendedTypes);
			this.AllImplementations = new List<IImplementation>(original.AllImplementations);
		}

		// Token: 0x0600017B RID: 379 RVA: 0x0000C650 File Offset: 0x0000A850
		public GenerationContext CopyContext()
		{
			return new GenerationContext(this);
		}

		// Token: 0x0600017C RID: 380 RVA: 0x0000C668 File Offset: 0x0000A868
		public string Evaluate(string format)
		{
			return this.Variables.Evaluate(format, new string[0]);
		}

		// Token: 0x0600017D RID: 381 RVA: 0x0000C908 File Offset: 0x0000AB08
		public IEnumerable<IImplementation> Implementations()
		{
			IImplementation implementation;
			foreach (IImplementation implementation2 in this.AllImplementations)
			{
				implementation = implementation2;
				if (Array.Exists<string>(this.Parameters.EntityImplementedInterfaces, (string interfaceName) => implementation.InterfaceName == interfaceName))
				{
					yield return implementation;
				}
			}
			yield break;
		}

		// Token: 0x04000072 RID: 114
		public Parameters Parameters;

		// Token: 0x04000073 RID: 115
		public IDictionary<string, string> Variables;

		// Token: 0x04000074 RID: 116
		public ISchemaLoader SchemaLoader;

		// Token: 0x04000075 RID: 117
		public IDictionary<Column, GenerationContext.ExtendedTypeAndName> ExtendedTypes;

		// Token: 0x04000076 RID: 118
		public List<IImplementation> AllImplementations = new List<IImplementation>();

		// Token: 0x02000029 RID: 41
		public class ExtendedTypeAndName
		{
			// Token: 0x04000077 RID: 119
			public Table Table;

			// Token: 0x04000078 RID: 120
			public INamedType Type;
		}
	}
}
