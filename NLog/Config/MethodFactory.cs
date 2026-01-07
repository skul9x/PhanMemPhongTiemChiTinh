using System;
using System.Collections.Generic;
using System.Reflection;
using NLog.Common;
using NLog.Internal;

namespace NLog.Config
{
	/// <summary>
	/// Factory for locating methods.
	/// </summary>
	/// <typeparam name="TClassAttributeType">The type of the class marker attribute.</typeparam>
	/// <typeparam name="TMethodAttributeType">The type of the method marker attribute.</typeparam>
	// Token: 0x02000035 RID: 53
	internal class MethodFactory<TClassAttributeType, TMethodAttributeType> : INamedItemFactory<MethodInfo, MethodInfo>, IFactory where TClassAttributeType : Attribute where TMethodAttributeType : NameBaseAttribute
	{
		/// <summary>
		/// Gets a collection of all registered items in the factory.
		/// </summary>
		/// <returns>
		/// Sequence of key/value pairs where each key represents the name
		/// of the item and value is the <see cref="T:System.Reflection.MethodInfo" /> of
		/// the item.
		/// </returns>
		// Token: 0x17000051 RID: 81
		// (get) Token: 0x0600016C RID: 364 RVA: 0x00005AE5 File Offset: 0x00003CE5
		public IDictionary<string, MethodInfo> AllRegisteredItems
		{
			get
			{
				return this.nameToMethodInfo;
			}
		}

		/// <summary>
		/// Scans the assembly for classes marked with <typeparamref name="TClassAttributeType" />
		/// and methods marked with <typeparamref name="TMethodAttributeType" /> and adds them 
		/// to the factory.
		/// </summary>
		/// <param name="theAssembly">The assembly.</param>
		/// <param name="prefix">The prefix to use for names.</param>
		// Token: 0x0600016D RID: 365 RVA: 0x00005AF0 File Offset: 0x00003CF0
		public void ScanAssembly(Assembly theAssembly, string prefix)
		{
			try
			{
				InternalLogger.Debug("ScanAssembly('{0}','{1}','{2}')", new object[]
				{
					theAssembly.FullName,
					typeof(TClassAttributeType),
					typeof(TMethodAttributeType)
				});
				foreach (Type type in theAssembly.SafeGetTypes())
				{
					this.RegisterType(type, prefix);
				}
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("Failed to add targets from '" + theAssembly.FullName + "': {0}", new object[]
				{
					ex
				});
			}
		}

		/// <summary>
		/// Registers the type.
		/// </summary>
		/// <param name="type">The type to register.</param>
		/// <param name="itemNamePrefix">The item name prefix.</param>
		// Token: 0x0600016E RID: 366 RVA: 0x00005BA0 File Offset: 0x00003DA0
		public void RegisterType(Type type, string itemNamePrefix)
		{
			if (type.IsDefined(typeof(TClassAttributeType), false))
			{
				foreach (MethodInfo methodInfo in type.GetMethods())
				{
					TMethodAttributeType[] array = (TMethodAttributeType[])methodInfo.GetCustomAttributes(typeof(TMethodAttributeType), false);
					foreach (TMethodAttributeType tmethodAttributeType in array)
					{
						this.RegisterDefinition(itemNamePrefix + tmethodAttributeType.Name, methodInfo);
					}
				}
			}
		}

		/// <summary>
		/// Clears contents of the factory.
		/// </summary>
		// Token: 0x0600016F RID: 367 RVA: 0x00005C2F File Offset: 0x00003E2F
		public void Clear()
		{
			this.nameToMethodInfo.Clear();
		}

		/// <summary>
		/// Registers the definition of a single method.
		/// </summary>
		/// <param name="name">The method name.</param>
		/// <param name="methodInfo">The method info.</param>
		// Token: 0x06000170 RID: 368 RVA: 0x00005C3C File Offset: 0x00003E3C
		public void RegisterDefinition(string name, MethodInfo methodInfo)
		{
			this.nameToMethodInfo[name] = methodInfo;
		}

		/// <summary>
		/// Tries to retrieve method by name.
		/// </summary>
		/// <param name="name">The method name.</param>
		/// <param name="result">The result.</param>
		/// <returns>A value of <c>true</c> if the method was found, <c>false</c> otherwise.</returns>
		// Token: 0x06000171 RID: 369 RVA: 0x00005C4B File Offset: 0x00003E4B
		public bool TryCreateInstance(string name, out MethodInfo result)
		{
			return this.nameToMethodInfo.TryGetValue(name, out result);
		}

		/// <summary>
		/// Retrieves method by name.
		/// </summary>
		/// <param name="name">Method name.</param>
		/// <returns>MethodInfo object.</returns>
		// Token: 0x06000172 RID: 370 RVA: 0x00005C5C File Offset: 0x00003E5C
		public MethodInfo CreateInstance(string name)
		{
			MethodInfo result;
			if (this.TryCreateInstance(name, out result))
			{
				return result;
			}
			throw new NLogConfigurationException("Unknown function: '" + name + "'");
		}

		/// <summary>
		/// Tries to get method definition.
		/// </summary>
		/// <param name="name">The method .</param>
		/// <param name="result">The result.</param>
		/// <returns>A value of <c>true</c> if the method was found, <c>false</c> otherwise.</returns>
		// Token: 0x06000173 RID: 371 RVA: 0x00005C8B File Offset: 0x00003E8B
		public bool TryGetDefinition(string name, out MethodInfo result)
		{
			return this.nameToMethodInfo.TryGetValue(name, out result);
		}

		// Token: 0x0400007C RID: 124
		private readonly Dictionary<string, MethodInfo> nameToMethodInfo = new Dictionary<string, MethodInfo>();
	}
}
