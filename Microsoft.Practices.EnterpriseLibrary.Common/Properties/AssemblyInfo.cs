using System;
using System.Diagnostics;
using System.Management.Instrumentation;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Runtime.ConstrainedExecution;
using System.Security;
using System.Security.Permissions;
using Microsoft.Practices.EnterpriseLibrary.Common.Configuration.Manageability;

[assembly: AssemblyVersion("4.1.0.0")]
[assembly: AssemblyCopyright("")]
[assembly: AssemblyTrademark("")]
[assembly: SecurityTransparent]
[assembly: CLSCompliant(true)]
[assembly: AssemblyProduct("Microsoft Enterprise Library for .NET")]
[assembly: AssemblyCompany("Microsoft Corporation")]
[assembly: AssemblyConfiguration("Release")]
[assembly: AssemblyTitle("Enterprise Library Shared Library")]
[assembly: ConfigurationSectionManageabilityProvider("instrumentationConfiguration", typeof(InstrumentationConfigurationSectionManageabilityProvider))]
[assembly: ReliabilityContract(Consistency.WillNotCorruptState, Cer.None)]
[assembly: Instrumented("root\\EnterpriseLibrary")]
[assembly: AllowPartiallyTrustedCallers]
[assembly: AssemblyDescription("Enterprise Library Shared Library")]
[assembly: WmiConfiguration("root\\EnterpriseLibrary", HostingModel = ManagementHostingModel.Decoupled, IdentifyLevel = false)]
[assembly: SecurityPermission(SecurityAction.RequestMinimum)]
[assembly: ReflectionPermission(SecurityAction.RequestMinimum)]
