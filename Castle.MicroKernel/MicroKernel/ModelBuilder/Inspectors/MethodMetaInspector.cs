using System;
using System.Collections;
using System.Configuration;
using System.Reflection;
using Castle.Core;
using Castle.Core.Configuration;
using Castle.MicroKernel.SubSystems.Conversion;

namespace Castle.MicroKernel.ModelBuilder.Inspectors
{
	// Token: 0x02000053 RID: 83
	public abstract class MethodMetaInspector : IContributeComponentModelConstruction
	{
		// Token: 0x06000177 RID: 375 RVA: 0x00006B50 File Offset: 0x00005B50
		public virtual void ProcessModel(IKernel kernel, ComponentModel model)
		{
			if (model == null)
			{
				throw new ArgumentNullException("model");
			}
			if (model.Configuration == null || model.Implementation == null)
			{
				return;
			}
			IConfiguration configuration = model.Configuration.Children[this.ObtainNodeName()];
			if (configuration == null)
			{
				return;
			}
			this.EnsureHasReferenceToConverter(kernel);
			foreach (object obj in configuration.Children)
			{
				IConfiguration configuration2 = (IConfiguration)obj;
				string text = configuration2.Name;
				if ("method".Equals(text))
				{
					text = configuration2.Attributes["name"];
				}
				this.AssertNameIsNotNull(text, model);
				MethodMetaModel metaModel = new MethodMetaModel(configuration2);
				if (this.IsValidMeta(model, metaModel))
				{
					bool shouldUseMetaModel = this.ShouldUseMetaModel;
					string signature = configuration2.Attributes["signature"];
					MethodInfo[] methods = this.GetMethods(model.Implementation, text, signature);
					if (methods.Length == 0)
					{
						string message = string.Format("The class {0} has tried to expose configuration for a method named {1} which could not be found.", model.Implementation.FullName, text);
						throw new ConfigurationErrorsException(message);
					}
					this.ProcessMeta(model, methods, metaModel);
					bool shouldUseMetaModel2 = this.ShouldUseMetaModel;
				}
			}
		}

		// Token: 0x06000178 RID: 376 RVA: 0x00006C90 File Offset: 0x00005C90
		protected virtual void ProcessMeta(ComponentModel model, MethodInfo[] methods, MethodMetaModel metaModel)
		{
		}

		// Token: 0x06000179 RID: 377 RVA: 0x00006C92 File Offset: 0x00005C92
		protected virtual bool IsValidMeta(ComponentModel model, MethodMetaModel metaModel)
		{
			return true;
		}

		// Token: 0x17000028 RID: 40
		// (get) Token: 0x0600017A RID: 378 RVA: 0x00006C95 File Offset: 0x00005C95
		protected virtual bool ShouldUseMetaModel
		{
			get
			{
				return false;
			}
		}

		// Token: 0x0600017B RID: 379
		protected abstract string ObtainNodeName();

		// Token: 0x0600017C RID: 380 RVA: 0x00006C98 File Offset: 0x00005C98
		private void AssertNameIsNotNull(string name, ComponentModel model)
		{
			if (name == null)
			{
				string message = string.Format("The configuration nodes within 'methods' for the component '{0}' does not have a name. You can either name the node as the method name or provide an attribute 'name'", model.Name);
				throw new ConfigurationErrorsException(message);
			}
		}

		// Token: 0x0600017D RID: 381 RVA: 0x00006CC0 File Offset: 0x00005CC0
		private void EnsureHasReferenceToConverter(IKernel kernel)
		{
			if (this.converter != null)
			{
				return;
			}
			this.converter = (ITypeConverter)kernel.GetSubSystem(SubSystemConstants.ConversionManagerKey);
		}

		// Token: 0x0600017E RID: 382 RVA: 0x00006CE4 File Offset: 0x00005CE4
		private MethodInfo[] GetMethods(Type implementation, string name, string signature)
		{
			if (signature == null || signature.Length == 0)
			{
				MethodInfo[] methods = implementation.GetMethods(MethodMetaInspector.AllMethods);
				ArrayList arrayList = new ArrayList();
				foreach (MethodInfo methodInfo in methods)
				{
					if (string.Compare(methodInfo.Name, name, true) == 0)
					{
						arrayList.Add(methodInfo);
					}
				}
				return (MethodInfo[])arrayList.ToArray(typeof(MethodInfo));
			}
			MethodInfo method = implementation.GetMethod(name, MethodMetaInspector.AllMethods, null, this.ConvertSignature(signature), null);
			if (method == null)
			{
				return new MethodInfo[0];
			}
			return new MethodInfo[]
			{
				method
			};
		}

		// Token: 0x0600017F RID: 383 RVA: 0x00006D88 File Offset: 0x00005D88
		private Type[] ConvertSignature(string signature)
		{
			string[] array = signature.Split(new char[]
			{
				';'
			});
			ArrayList arrayList = new ArrayList();
			foreach (string text in array)
			{
				try
				{
					arrayList.Add(this.converter.PerformConversion(text, typeof(Type)));
				}
				catch (Exception)
				{
					string message = string.Format("The signature {0} contains an entry type {1} that could not be converted to System.Type. Check the inner exception for details", signature, text);
					throw new ConfigurationErrorsException(message);
				}
			}
			return (Type[])arrayList.ToArray(typeof(Type));
		}

		// Token: 0x04000064 RID: 100
		private static readonly BindingFlags AllMethods = BindingFlags.IgnoreCase | BindingFlags.Instance | BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.IgnoreReturn;

		// Token: 0x04000065 RID: 101
		private ITypeConverter converter;
	}
}
