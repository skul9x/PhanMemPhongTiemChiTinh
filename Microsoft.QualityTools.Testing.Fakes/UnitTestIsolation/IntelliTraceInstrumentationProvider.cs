using System;
using System.ComponentModel;
using System.Globalization;
using System.Reflection;
using Microsoft.Win32;

namespace Microsoft.QualityTools.Testing.Fakes.UnitTestIsolation
{
	// Token: 0x02000107 RID: 263
	internal sealed class IntelliTraceInstrumentationProvider : IUnitTestIsolationInstrumentationProvider
	{
		// Token: 0x060003A5 RID: 933 RVA: 0x00009218 File Offset: 0x00007418
		public void Initialize()
		{
			string text = this.ResolveProfilerPath();
			this.profilerModule = IntelliTraceInstrumentationProvider.LoadProfilerModule(text);
			this.setDetourProvider = LibraryMethods.GetFunction<NativeSetDetourProvider>(this.profilerModule, "SetDetourProvider");
			this.canDetour = LibraryMethods.GetFunction<NativeCanDetour>(this.profilerModule, "CanDetour");
			if (this.setDetourProvider(IntelliTraceInstrumentationProvider.detourProviderAddress) != 0)
			{
				throw new UnitTestIsolationException(string.Format(CultureInfo.CurrentCulture, FakesFrameworkResources.FailedToSetDetourProvider, new object[]
				{
					text
				}));
			}
			this.enabled = true;
		}

		// Token: 0x060003A6 RID: 934 RVA: 0x0000929E File Offset: 0x0000749E
		public bool IsDetoursEnabled()
		{
			return this.enabled;
		}

		// Token: 0x060003A7 RID: 935 RVA: 0x000092A6 File Offset: 0x000074A6
		public bool CanDetour(MethodBase method)
		{
			if (method == null)
			{
				throw new ArgumentNullException("method");
			}
			if (!this.IsDetoursEnabled())
			{
				throw new InvalidOperationException();
			}
			return this.canDetour(method.Module.ModuleVersionId, method.MetadataToken);
		}

		// Token: 0x060003A8 RID: 936 RVA: 0x000092E0 File Offset: 0x000074E0
		public IDisposable AcquireProtectingThreadContext()
		{
			return new IntelliTraceInstrumentationProvider.ProtectingContext();
		}

		// Token: 0x1700004D RID: 77
		// (get) Token: 0x060003A9 RID: 937 RVA: 0x000092E7 File Offset: 0x000074E7
		public bool IsThreadProtected
		{
			get
			{
				return IntelliTraceInstrumentationProvider.ProtectingContext.IsThreadProtected;
			}
		}

		// Token: 0x1700004E RID: 78
		// (get) Token: 0x060003AA RID: 938 RVA: 0x000092EE File Offset: 0x000074EE
		// (set) Token: 0x060003AB RID: 939 RVA: 0x000092F6 File Offset: 0x000074F6
		internal RegistryKey ClassesRootKey
		{
			get
			{
				return this.classesRootKey;
			}
			set
			{
				this.classesRootKey = value;
			}
		}

		// Token: 0x060003AC RID: 940 RVA: 0x00009300 File Offset: 0x00007500
		private string ResolveProfilerPath()
		{
			string environmentVariable = Environment.GetEnvironmentVariable("COR_PROFILER_PATH", EnvironmentVariableTarget.Process);
			if (!string.IsNullOrEmpty(environmentVariable))
			{
				FakesTraceSources.Runtime.TraceInformation(FakesFrameworkResources.ProfilerPathTraceMessage, new object[]
				{
					"COR_PROFILER_PATH",
					environmentVariable
				});
				return environmentVariable;
			}
			string environmentVariable2 = Environment.GetEnvironmentVariable("COR_PROFILER", EnvironmentVariableTarget.Process);
			if (!string.IsNullOrEmpty(environmentVariable2))
			{
				FakesTraceSources.Runtime.TraceInformation(FakesFrameworkResources.ProfilerClassIdTraceMessage, new object[]
				{
					"COR_PROFILER",
					environmentVariable2
				});
				string text = "CLSID\\" + environmentVariable2 + "\\InprocServer32";
				SYSTEM_INFO system_INFO = default(SYSTEM_INFO);
				NativeMethods.GetSystemInfo(ref system_INFO);
				if (IntPtr.Size == 4 && system_INFO.wProcessorArchitecture == PROCESSOR_ARCHITECTURE.PROCESSOR_ARCHITECTURE_AMD64)
				{
					text = "Wow6432Node\\" + text;
				}
				FakesTraceSources.Runtime.TraceInformation(FakesFrameworkResources.ProfilerRegistryPathTraceMessage, new object[]
				{
					text
				});
				using (RegistryKey registryKey = this.classesRootKey.OpenSubKey(text))
				{
					if (registryKey == null)
					{
						throw new UnitTestIsolationException(string.Format(CultureInfo.CurrentCulture, FakesFrameworkResources.FailedToOpenProfilerRegistryKey, new object[]
						{
							text
						}));
					}
					return (string)registryKey.GetValue(null);
				}
			}
			throw new UnitTestIsolationException(FakesFrameworkResources.FailedToResolveProfilerPath);
		}

		// Token: 0x060003AD RID: 941 RVA: 0x00009458 File Offset: 0x00007658
		private static IntPtr LoadProfilerModule(string profilerPath)
		{
			IntPtr moduleHandle;
			try
			{
				moduleHandle = LibraryMethods.GetModuleHandle(profilerPath);
			}
			catch (Win32Exception ex)
			{
				throw new UnitTestIsolationException(string.Format(CultureInfo.CurrentCulture, FakesFrameworkResources.FailedToGetProfilerModuleHandle, new object[]
				{
					profilerPath,
					ex.Message
				}), ex);
			}
			return moduleHandle;
		}

		// Token: 0x060003AE RID: 942 RVA: 0x000094AC File Offset: 0x000076AC
		internal static void DetourProvider(object receiver, RuntimeMethodHandle methodHandle, RuntimeTypeHandle declaringTypeHandle, RuntimeTypeHandle[] genericMethodTypeArgumentHandles, out object detourDelegate, out IntPtr detourPointer)
		{
			detourDelegate = null;
			detourPointer = IntPtr.Zero;
			if (IntelliTraceInstrumentationProvider.ProtectingContext.IsThreadProtected)
			{
				return;
			}
			using (new IntelliTraceInstrumentationProvider.ProtectingContext())
			{
				MethodBase methodBase = MethodBase.GetMethodFromHandle(methodHandle, declaringTypeHandle);
				if (methodBase.IsGenericMethodDefinition)
				{
					Type[] array = new Type[genericMethodTypeArgumentHandles.Length];
					for (int i = 0; i < genericMethodTypeArgumentHandles.Length; i++)
					{
						array[i] = Type.GetTypeFromHandle(genericMethodTypeArgumentHandles[i]);
					}
					methodBase = ((MethodInfo)methodBase).MakeGenericMethod(array);
				}
				detourDelegate = UnitTestIsolationRuntime.GetDetour(receiver, methodBase);
				if (detourDelegate != null)
				{
					detourPointer = detourDelegate.GetType().GetMethod("Invoke").MethodHandle.GetFunctionPointer();
				}
			}
		}

		// Token: 0x0400005C RID: 92
		private static IntPtr detourProviderAddress = typeof(IntelliTraceInstrumentationProvider).GetMethod("DetourProvider", BindingFlags.Static | BindingFlags.NonPublic).MethodHandle.GetFunctionPointer();

		// Token: 0x0400005D RID: 93
		private IntPtr profilerModule;

		// Token: 0x0400005E RID: 94
		private NativeSetDetourProvider setDetourProvider;

		// Token: 0x0400005F RID: 95
		private NativeCanDetour canDetour;

		// Token: 0x04000060 RID: 96
		private bool enabled;

		// Token: 0x04000061 RID: 97
		private RegistryKey classesRootKey = Registry.ClassesRoot;

		// Token: 0x02000108 RID: 264
		private sealed class ProtectingContext : IDisposable
		{
			// Token: 0x060003B1 RID: 945 RVA: 0x000095BC File Offset: 0x000077BC
			public ProtectingContext()
			{
				IntelliTraceInstrumentationProvider.ProtectingContext.instanceCount++;
			}

			// Token: 0x1700004F RID: 79
			// (get) Token: 0x060003B2 RID: 946 RVA: 0x000095D0 File Offset: 0x000077D0
			public static bool IsThreadProtected
			{
				get
				{
					return IntelliTraceInstrumentationProvider.ProtectingContext.instanceCount > 0;
				}
			}

			// Token: 0x060003B3 RID: 947 RVA: 0x000095DA File Offset: 0x000077DA
			public void Dispose()
			{
				IntelliTraceInstrumentationProvider.ProtectingContext.instanceCount--;
			}

			// Token: 0x04000062 RID: 98
			[ThreadStatic]
			private static int instanceCount;
		}
	}
}
