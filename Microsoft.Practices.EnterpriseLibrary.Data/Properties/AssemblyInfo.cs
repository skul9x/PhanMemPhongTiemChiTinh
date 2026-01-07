using System;
using System.Diagnostics;
using System.Management.Instrumentation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Security.Permissions;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;
using Microsoft.Practices.EnterpriseLibrary.Data.Configuration.Manageability;

[assembly: AssemblyVersion("4.1.0.0")]
[assembly: AssemblyTrademark("")]
[assembly: Instrumented("root\\EnterpriseLibrary")]
[assembly: WmiConfiguration("root\\EnterpriseLibrary", HostingModel = ManagementHostingModel.Decoupled, IdentifyLevel = false)]
[assembly: AssemblyCopyright("")]
[assembly: ReliabilityContract(Consistency.WillNotCorruptState, Cer.None)]
[assembly: AssemblyTitle("Enterprise Library Data Access Application Block")]
[assembly: AssemblyDescription("Enterprise Library Data Access Application Block")]
[assembly: AllowPartiallyTrustedCallers]
[assembly: SecurityTransparent]
[assembly: ConfigurationSectionManageabilityProvider("connectionStrings", typeof(ConnectionStringsManageabilityProvider))]
[assembly: ConfigurationSectionManageabilityProvider("dataConfiguration", typeof(DatabaseSettingsManageabilityProvider))]
[assembly: ConfigurationSectionManageabilityProvider("oracleConnectionSettings", typeof(OracleConnectionSettingsManageabilityProvider))]
[assembly: CLSCompliant(true)]
[assembly: AssemblyProduct("Microsoft Enterprise Library for .NET")]
[assembly: AssemblyCompany("Microsoft Corporation")]
[assembly: AssemblyConfiguration("Release")]
[assembly: SecurityPermission(SecurityAction.RequestMinimum)]
