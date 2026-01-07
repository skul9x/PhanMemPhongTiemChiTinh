using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using NLog.Common;
using NLog.Config;
using NLog.Internal;

namespace NLog.Targets
{
	/// <summary>
	/// Increments specified performance counter on each write.
	/// </summary>
	/// <seealso href="http://nlog-project.org/wiki/PerformanceCounter_target">Documentation on NLog Wiki</seealso>
	/// <example>
	/// <p>
	/// To set up the target in the <a href="config.html">configuration file</a>, 
	/// use the following syntax:
	/// </p>
	/// <code lang="XML" source="examples/targets/Configuration File/PerfCounter/NLog.config" />
	/// <p>
	/// This assumes just one target and a single rule. More configuration
	/// options are described <a href="config.html">here</a>.
	/// </p>
	/// <p>
	/// To set up the log target programmatically use code like this:
	/// </p>
	/// <code lang="C#" source="examples/targets/Configuration API/PerfCounter/Simple/Example.cs" />
	/// </example>
	/// <remarks>
	/// TODO:
	/// 1. Unable to create a category allowing multiple counter instances (.Net 2.0 API only, probably)
	/// 2. Is there any way of adding new counters without deleting the whole category?
	/// 3. There should be some mechanism of resetting the counter (e.g every day starts from 0), or auto-switching to 
	///    another counter instance (with dynamic creation of new instance). This could be done with layouts. 
	/// </remarks>
	// Token: 0x0200011B RID: 283
	[Target("PerfCounter")]
	public class PerformanceCounterTarget : Target, IInstallable
	{
		/// <summary>
		/// Initializes a new instance of the <see cref="T:NLog.Targets.PerformanceCounterTarget" /> class.
		/// </summary>
		// Token: 0x06000930 RID: 2352 RVA: 0x000193A6 File Offset: 0x000175A6
		public PerformanceCounterTarget()
		{
			this.CounterType = PerformanceCounterType.NumberOfItems32;
			this.InstanceName = string.Empty;
			this.CounterHelp = string.Empty;
		}

		/// <summary>
		/// Gets or sets a value indicating whether performance counter should be automatically created.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170001DF RID: 479
		// (get) Token: 0x06000931 RID: 2353 RVA: 0x000193CF File Offset: 0x000175CF
		// (set) Token: 0x06000932 RID: 2354 RVA: 0x000193D7 File Offset: 0x000175D7
		public bool AutoCreate { get; set; }

		/// <summary>
		/// Gets or sets the name of the performance counter category.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170001E0 RID: 480
		// (get) Token: 0x06000933 RID: 2355 RVA: 0x000193E0 File Offset: 0x000175E0
		// (set) Token: 0x06000934 RID: 2356 RVA: 0x000193E8 File Offset: 0x000175E8
		[RequiredParameter]
		public string CategoryName { get; set; }

		/// <summary>
		/// Gets or sets the name of the performance counter.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170001E1 RID: 481
		// (get) Token: 0x06000935 RID: 2357 RVA: 0x000193F1 File Offset: 0x000175F1
		// (set) Token: 0x06000936 RID: 2358 RVA: 0x000193F9 File Offset: 0x000175F9
		[RequiredParameter]
		public string CounterName { get; set; }

		/// <summary>
		/// Gets or sets the performance counter instance name.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170001E2 RID: 482
		// (get) Token: 0x06000937 RID: 2359 RVA: 0x00019402 File Offset: 0x00017602
		// (set) Token: 0x06000938 RID: 2360 RVA: 0x0001940A File Offset: 0x0001760A
		public string InstanceName { get; set; }

		/// <summary>
		/// Gets or sets the counter help text.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170001E3 RID: 483
		// (get) Token: 0x06000939 RID: 2361 RVA: 0x00019413 File Offset: 0x00017613
		// (set) Token: 0x0600093A RID: 2362 RVA: 0x0001941B File Offset: 0x0001761B
		public string CounterHelp { get; set; }

		/// <summary>
		/// Gets or sets the performance counter type.
		/// </summary>
		/// <docgen category="Performance Counter Options" order="10" />
		// Token: 0x170001E4 RID: 484
		// (get) Token: 0x0600093B RID: 2363 RVA: 0x00019424 File Offset: 0x00017624
		// (set) Token: 0x0600093C RID: 2364 RVA: 0x0001942C File Offset: 0x0001762C
		[DefaultValue(PerformanceCounterType.NumberOfItems32)]
		public PerformanceCounterType CounterType { get; set; }

		/// <summary>
		/// Performs installation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x0600093D RID: 2365 RVA: 0x00019448 File Offset: 0x00017648
		public void Install(InstallationContext installationContext)
		{
			Dictionary<string, List<PerformanceCounterTarget>> dictionary = base.LoggingConfiguration.AllTargets.OfType<PerformanceCounterTarget>().BucketSort((PerformanceCounterTarget c) => c.CategoryName);
			string categoryName = this.CategoryName;
			if (dictionary[categoryName].Any((PerformanceCounterTarget c) => c.created))
			{
				installationContext.Trace("Category '{0}' has already been installed.", new object[]
				{
					categoryName
				});
				return;
			}
			try
			{
				PerformanceCounterCategoryType performanceCounterCategoryType;
				CounterCreationDataCollection counterCreationDataCollection = PerformanceCounterTarget.GetCounterCreationDataCollection(dictionary[this.CategoryName], out performanceCounterCategoryType);
				if (PerformanceCounterCategory.Exists(categoryName))
				{
					installationContext.Debug("Deleting category '{0}'", new object[]
					{
						categoryName
					});
					PerformanceCounterCategory.Delete(categoryName);
				}
				installationContext.Debug("Creating category '{0}' with {1} counter(s) (Type: {2})", new object[]
				{
					categoryName,
					counterCreationDataCollection.Count,
					performanceCounterCategoryType
				});
				foreach (object obj in counterCreationDataCollection)
				{
					CounterCreationData counterCreationData = (CounterCreationData)obj;
					installationContext.Trace("  Counter: '{0}' Type: ({1}) Help: {2}", new object[]
					{
						counterCreationData.CounterName,
						counterCreationData.CounterType,
						counterCreationData.CounterHelp
					});
				}
				PerformanceCounterCategory.Create(categoryName, "Category created by NLog", performanceCounterCategoryType, counterCreationDataCollection);
			}
			catch (Exception ex)
			{
				if (ex.MustBeRethrown())
				{
					throw;
				}
				if (!installationContext.IgnoreFailures)
				{
					installationContext.Error("Error creating category '{0}': {1}", new object[]
					{
						categoryName,
						ex.Message
					});
					throw;
				}
				installationContext.Warning("Error creating category '{0}': {1}", new object[]
				{
					categoryName,
					ex.Message
				});
			}
			finally
			{
				foreach (PerformanceCounterTarget performanceCounterTarget in dictionary[categoryName])
				{
					performanceCounterTarget.created = true;
				}
			}
		}

		/// <summary>
		/// Performs uninstallation which requires administrative permissions.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		// Token: 0x0600093E RID: 2366 RVA: 0x000196D0 File Offset: 0x000178D0
		public void Uninstall(InstallationContext installationContext)
		{
			string categoryName = this.CategoryName;
			if (PerformanceCounterCategory.Exists(categoryName))
			{
				installationContext.Debug("Deleting category '{0}'", new object[]
				{
					categoryName
				});
				PerformanceCounterCategory.Delete(categoryName);
				return;
			}
			installationContext.Debug("Category '{0}' does not exist.", new object[]
			{
				categoryName
			});
		}

		/// <summary>
		/// Determines whether the item is installed.
		/// </summary>
		/// <param name="installationContext">The installation context.</param>
		/// <returns>
		/// Value indicating whether the item is installed or null if it is not possible to determine.
		/// </returns>
		// Token: 0x0600093F RID: 2367 RVA: 0x00019721 File Offset: 0x00017921
		public bool? IsInstalled(InstallationContext installationContext)
		{
			if (!PerformanceCounterCategory.Exists(this.CategoryName))
			{
				return new bool?(false);
			}
			return new bool?(PerformanceCounterCategory.CounterExists(this.CounterName, this.CategoryName));
		}

		/// <summary>
		/// Increments the configured performance counter.
		/// </summary>
		/// <param name="logEvent">Log event.</param>
		// Token: 0x06000940 RID: 2368 RVA: 0x0001974D File Offset: 0x0001794D
		protected override void Write(LogEventInfo logEvent)
		{
			if (this.EnsureInitialized())
			{
				this.perfCounter.Increment();
			}
		}

		/// <summary>
		/// Closes the target and releases any unmanaged resources.
		/// </summary>
		// Token: 0x06000941 RID: 2369 RVA: 0x00019763 File Offset: 0x00017963
		protected override void CloseTarget()
		{
			base.CloseTarget();
			if (this.perfCounter != null)
			{
				this.perfCounter.Close();
				this.perfCounter = null;
			}
			this.initialized = false;
		}

		// Token: 0x06000942 RID: 2370 RVA: 0x0001978C File Offset: 0x0001798C
		private static CounterCreationDataCollection GetCounterCreationDataCollection(IEnumerable<PerformanceCounterTarget> countersInCategory, out PerformanceCounterCategoryType categoryType)
		{
			categoryType = PerformanceCounterCategoryType.SingleInstance;
			CounterCreationDataCollection counterCreationDataCollection = new CounterCreationDataCollection();
			foreach (PerformanceCounterTarget performanceCounterTarget in countersInCategory)
			{
				if (!string.IsNullOrEmpty(performanceCounterTarget.InstanceName))
				{
					categoryType = PerformanceCounterCategoryType.MultiInstance;
				}
				counterCreationDataCollection.Add(new CounterCreationData(performanceCounterTarget.CounterName, performanceCounterTarget.CounterHelp, performanceCounterTarget.CounterType));
			}
			return counterCreationDataCollection;
		}

		/// <summary>
		/// Ensures that the performance counter has been initialized.
		/// </summary>
		/// <returns>True if the performance counter is operational, false otherwise.</returns>
		// Token: 0x06000943 RID: 2371 RVA: 0x00019808 File Offset: 0x00017A08
		private bool EnsureInitialized()
		{
			if (!this.initialized)
			{
				this.initialized = true;
				if (this.AutoCreate)
				{
					using (InstallationContext installationContext = new InstallationContext())
					{
						this.Install(installationContext);
					}
				}
				try
				{
					this.perfCounter = new PerformanceCounter(this.CategoryName, this.CounterName, this.InstanceName, false);
				}
				catch (Exception ex)
				{
					if (ex.MustBeRethrown())
					{
						throw;
					}
					InternalLogger.Error("Cannot open performance counter {0}/{1}/{2}: {3}", new object[]
					{
						this.CategoryName,
						this.CounterName,
						this.InstanceName,
						ex
					});
				}
			}
			return this.perfCounter != null;
		}

		// Token: 0x040002DB RID: 731
		private PerformanceCounter perfCounter;

		// Token: 0x040002DC RID: 732
		private bool initialized;

		// Token: 0x040002DD RID: 733
		private bool created;
	}
}
