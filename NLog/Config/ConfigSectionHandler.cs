using System;
using System.Configuration;
using System.Xml;
using NLog.Common;
using NLog.Internal;

namespace NLog.Config
{
	/// <summary>
	/// NLog configuration section handler class for configuring NLog from App.config.
	/// </summary>
	// Token: 0x02000026 RID: 38
	public sealed class ConfigSectionHandler : IConfigurationSectionHandler
	{
		/// <summary>
		/// Creates a configuration section handler.
		/// </summary>
		/// <param name="parent">Parent object.</param>
		/// <param name="configContext">Configuration context object.</param>
		/// <param name="section">Section XML node.</param>
		/// <returns>The created section handler object.</returns>
		// Token: 0x060000F9 RID: 249 RVA: 0x00004660 File Offset: 0x00002860
		object IConfigurationSectionHandler.Create(object parent, object configContext, XmlNode section)
		{
			object result;
			try
			{
				string configurationFile = AppDomain.CurrentDomain.SetupInformation.ConfigurationFile;
				result = new XmlLoggingConfiguration((XmlElement)section, configurationFile);
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				InternalLogger.Error("ConfigSectionHandler error: {0}", new object[]
				{
					ex
				});
				throw;
			}
			return result;
		}
	}
}
