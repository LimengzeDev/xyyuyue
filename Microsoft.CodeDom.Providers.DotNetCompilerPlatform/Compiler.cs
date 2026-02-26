using System;
using System.CodeDom;
using System.CodeDom.Compiler;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Reflection;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using System.Text;

namespace Microsoft.CodeDom.Providers.DotNetCompilerPlatform
{
	// Token: 0x02000003 RID: 3
	internal abstract class Compiler : ICodeCompiler
	{
		// Token: 0x06000006 RID: 6 RVA: 0x00002124 File Offset: 0x00000324
		public Compiler(CodeDomProvider codeDomProvider, ICompilerSettings compilerSettings)
		{
			this._codeDomProvider = codeDomProvider;
			this._compilerSettings = compilerSettings;
		}

		// Token: 0x06000007 RID: 7 RVA: 0x0000213A File Offset: 0x0000033A
		public CompilerResults CompileAssemblyFromDom(CompilerParameters options, CodeCompileUnit compilationUnit)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (compilationUnit == null)
			{
				throw new ArgumentNullException("compilationUnit");
			}
			return this.CompileAssemblyFromDomBatch(options, new CodeCompileUnit[]
			{
				compilationUnit
			});
		}

		// Token: 0x06000008 RID: 8 RVA: 0x0000216C File Offset: 0x0000036C
		public CompilerResults CompileAssemblyFromDomBatch(CompilerParameters options, CodeCompileUnit[] compilationUnits)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (compilationUnits == null)
			{
				throw new ArgumentNullException("compilationUnits");
			}
			CompilerResults result;
			try
			{
				IEnumerable<string> source = compilationUnits.Select(delegate(CodeCompileUnit c)
				{
					StringWriter stringWriter = new StringWriter();
					this._codeDomProvider.GenerateCodeFromCompileUnit(c, stringWriter, new CodeGeneratorOptions());
					return stringWriter.ToString();
				});
				result = this.FromSourceBatch(options, source.ToArray<string>());
			}
			finally
			{
				options.TempFiles.Delete();
			}
			return result;
		}

		// Token: 0x06000009 RID: 9 RVA: 0x000021D8 File Offset: 0x000003D8
		public CompilerResults CompileAssemblyFromFile(CompilerParameters options, string fileName)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (fileName == null)
			{
				throw new ArgumentNullException("fileName");
			}
			return this.CompileAssemblyFromFileBatch(options, new string[]
			{
				fileName
			});
		}

		// Token: 0x0600000A RID: 10 RVA: 0x00002208 File Offset: 0x00000408
		public CompilerResults CompileAssemblyFromFileBatch(CompilerParameters options, string[] fileNames)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (fileNames == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			CompilerResults result;
			try
			{
				for (int i = 0; i < fileNames.Length; i++)
				{
					using (File.OpenRead(fileNames[i]))
					{
					}
				}
				result = this.FromFileBatch(options, fileNames);
			}
			finally
			{
				options.TempFiles.Delete();
			}
			return result;
		}

		// Token: 0x0600000B RID: 11 RVA: 0x0000228C File Offset: 0x0000048C
		public CompilerResults CompileAssemblyFromSource(CompilerParameters options, string source)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (source == null)
			{
				throw new ArgumentNullException("source");
			}
			return this.CompileAssemblyFromSourceBatch(options, new string[]
			{
				source
			});
		}

		// Token: 0x0600000C RID: 12 RVA: 0x000022BC File Offset: 0x000004BC
		public CompilerResults CompileAssemblyFromSourceBatch(CompilerParameters options, string[] sources)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (sources == null)
			{
				throw new ArgumentNullException("sources");
			}
			CompilerResults result;
			try
			{
				result = this.FromSourceBatch(options, sources);
			}
			finally
			{
				options.TempFiles.Delete();
			}
			return result;
		}

		// Token: 0x17000003 RID: 3
		// (get) Token: 0x0600000D RID: 13
		protected abstract string FileExtension { get; }

		// Token: 0x17000004 RID: 4
		// (get) Token: 0x0600000E RID: 14 RVA: 0x00002310 File Offset: 0x00000510
		protected virtual string CompilerName
		{
			get
			{
				if (this._compilerFullPath == null)
				{
					this._compilerFullPath = this._compilerSettings.CompilerFullPath;
					using (File.OpenRead(this._compilerFullPath))
					{
					}
				}
				return this._compilerFullPath;
			}
		}

		// Token: 0x0600000F RID: 15
		protected abstract void ProcessCompilerOutputLine(CompilerResults results, string line);

		// Token: 0x06000010 RID: 16
		protected abstract string CmdArgsFromParameters(CompilerParameters options);

		// Token: 0x17000005 RID: 5
		// (get) Token: 0x06000011 RID: 17
		protected abstract string FullPathsOption { get; }

		// Token: 0x06000012 RID: 18 RVA: 0x00002364 File Offset: 0x00000564
		protected virtual void FixUpCompilerParameters(CompilerParameters options)
		{
			Compiler.FixTreatWarningsAsErrors(options);
		}

		// Token: 0x06000013 RID: 19 RVA: 0x0000236C File Offset: 0x0000056C
		private string GetCompilationArgumentString(CompilerParameters options)
		{
			this.FixUpCompilerParameters(options);
			return this.CmdArgsFromParameters(options);
		}

		// Token: 0x06000014 RID: 20 RVA: 0x0000237C File Offset: 0x0000057C
		private static void FixTreatWarningsAsErrors(CompilerParameters parameters)
		{
			parameters.TreatWarningsAsErrors = false;
		}

		// Token: 0x06000015 RID: 21 RVA: 0x00002388 File Offset: 0x00000588
		private CompilerResults FromSourceBatch(CompilerParameters options, string[] sources)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (sources == null)
			{
				throw new ArgumentNullException("sources");
			}
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			string[] array = new string[sources.Length];
			CompilerResults result = null;
			try
			{
				WindowsImpersonationContext impersonation = Compiler.RevertImpersonation();
				try
				{
					for (int i = 0; i < sources.Length; i++)
					{
						string text = options.TempFiles.AddExtension(i + this.FileExtension);
						FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.Read);
						try
						{
							using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
							{
								streamWriter.Write(sources[i]);
								streamWriter.Flush();
							}
						}
						finally
						{
							fileStream.Close();
						}
						array[i] = text;
					}
					result = this.FromFileBatch(options, array);
				}
				finally
				{
					Compiler.ReImpersonate(impersonation);
				}
			}
			catch
			{
				throw;
			}
			return result;
		}

		// Token: 0x06000016 RID: 22 RVA: 0x00002490 File Offset: 0x00000690
		private CompilerResults FromFileBatch(CompilerParameters options, string[] fileNames)
		{
			if (options == null)
			{
				throw new ArgumentNullException("options");
			}
			if (fileNames == null)
			{
				throw new ArgumentNullException("fileNames");
			}
			new SecurityPermission(SecurityPermissionFlag.UnmanagedCode).Demand();
			string file = null;
			int num = 0;
			CompilerResults compilerResults = new CompilerResults(options.TempFiles);
			new SecurityPermission(SecurityPermissionFlag.ControlEvidence).Assert();
			try
			{
				compilerResults.Evidence = options.Evidence;
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			bool flag = false;
			if (options.OutputAssembly == null || options.OutputAssembly.Length == 0)
			{
				string fileExtension = options.GenerateExecutable ? "exe" : "dll";
				options.OutputAssembly = compilerResults.TempFiles.AddExtension(fileExtension, !options.GenerateInMemory);
				new FileStream(options.OutputAssembly, FileMode.Create, FileAccess.ReadWrite).Close();
				flag = true;
			}
			string text = "pdb";
			if (options.CompilerOptions != null && -1 != CultureInfo.InvariantCulture.CompareInfo.IndexOf(options.CompilerOptions, "/debug:pdbonly", CompareOptions.IgnoreCase))
			{
				compilerResults.TempFiles.AddExtension(text, true);
			}
			else
			{
				compilerResults.TempFiles.AddExtension(text);
			}
			string text2 = this.GetCompilationArgumentString(options) + " " + Compiler.JoinStringArray(fileNames, " ");
			string responseFileCmdArgs = this.GetResponseFileCmdArgs(options, text2);
			string text3 = null;
			if (responseFileCmdArgs != null)
			{
				text3 = text2;
				text2 = responseFileCmdArgs;
			}
			if (this._compilerSettings.CompilerServerTimeToLive > 0)
			{
				text2 = string.Format("/shared /keepalive:\"{0}\" {1}", this._compilerSettings.CompilerServerTimeToLive, text2);
			}
			this.Compile(options, this.CompilerName, text2, ref file, ref num);
			compilerResults.NativeCompilerReturnValue = num;
			if (num != 0 || options.WarningLevel > 0)
			{
				string[] array = Compiler.ReadAllLines(file, Encoding.UTF8, FileShare.ReadWrite);
				bool flag2 = false;
				foreach (string text4 in array)
				{
					if (!flag2 && text3 != null && text4.Contains(text2))
					{
						flag2 = true;
						string value = string.Format("{0}>{1} {2}", Environment.CurrentDirectory, this.CompilerName, text3);
						compilerResults.Output.Add(value);
					}
					else
					{
						compilerResults.Output.Add(text4);
					}
					this.ProcessCompilerOutputLine(compilerResults, text4);
				}
				if (num != 0 && flag)
				{
					File.Delete(options.OutputAssembly);
				}
			}
			if (num != 0 || compilerResults.Errors.HasErrors || !options.GenerateInMemory)
			{
				compilerResults.PathToAssembly = options.OutputAssembly;
				return compilerResults;
			}
			byte[] rawAssembly = File.ReadAllBytes(options.OutputAssembly);
			byte[] rawSymbolStore = null;
			try
			{
				string path = options.TempFiles.BasePath + "." + text;
				if (File.Exists(path))
				{
					rawSymbolStore = File.ReadAllBytes(path);
				}
			}
			catch
			{
				rawSymbolStore = null;
			}
			new SecurityPermission(SecurityPermissionFlag.ControlEvidence).Assert();
			try
			{
				compilerResults.CompiledAssembly = Assembly.Load(rawAssembly, rawSymbolStore, options.Evidence);
			}
			finally
			{
				CodeAccessPermission.RevertAssert();
			}
			return compilerResults;
		}

		// Token: 0x06000017 RID: 23 RVA: 0x0000277C File Offset: 0x0000097C
		private static void ReImpersonate(WindowsImpersonationContext impersonation)
		{
			impersonation.Undo();
		}

		// Token: 0x06000018 RID: 24 RVA: 0x00002784 File Offset: 0x00000984
		[PermissionSet(SecurityAction.LinkDemand, Unrestricted = true)]
		[SecurityPermission(SecurityAction.Assert, ControlPrincipal = true, UnmanagedCode = true)]
		private static WindowsImpersonationContext RevertImpersonation()
		{
			return WindowsIdentity.Impersonate(new IntPtr(0));
		}

		// Token: 0x06000019 RID: 25 RVA: 0x00002794 File Offset: 0x00000994
		private static string[] ReadAllLines(string file, Encoding encoding, FileShare share)
		{
			string[] result;
			using (FileStream fileStream = File.Open(file, FileMode.Open, FileAccess.Read, share))
			{
				List<string> list = new List<string>();
				using (StreamReader streamReader = new StreamReader(fileStream, encoding))
				{
					string item;
					while ((item = streamReader.ReadLine()) != null)
					{
						list.Add(item);
					}
				}
				result = list.ToArray();
			}
			return result;
		}

		// Token: 0x0600001A RID: 26 RVA: 0x0000280C File Offset: 0x00000A0C
		private void Compile(CompilerParameters options, string compilerFullPath, string arguments, ref string outputFile, ref int nativeReturnValue)
		{
			string text = null;
			string cmd = "\"" + compilerFullPath + "\" " + arguments;
			outputFile = options.TempFiles.AddExtension("out");
			bool flag = false;
			string text2 = null;
			if (AppSettings.DisableProfilingDuringCompilation)
			{
				text2 = Environment.GetEnvironmentVariable("COR_ENABLE_PROFILING", EnvironmentVariableTarget.Process);
				if (text2 != "0")
				{
					Environment.SetEnvironmentVariable("COR_ENABLE_PROFILING", "0", EnvironmentVariableTarget.Process);
					flag = true;
				}
			}
			nativeReturnValue = Executor.ExecWaitWithCapture(options.UserToken, cmd, Environment.CurrentDirectory, options.TempFiles, ref outputFile, ref text);
			if (flag)
			{
				Environment.SetEnvironmentVariable("COR_ENABLE_PROFILING", text2, EnvironmentVariableTarget.Process);
			}
		}

		// Token: 0x0600001B RID: 27 RVA: 0x000028A4 File Offset: 0x00000AA4
		private string GetResponseFileCmdArgs(CompilerParameters options, string cmdArgs)
		{
			string text = options.TempFiles.AddExtension("cmdline");
			FileStream fileStream = new FileStream(text, FileMode.Create, FileAccess.Write, FileShare.Read);
			try
			{
				using (StreamWriter streamWriter = new StreamWriter(fileStream, Encoding.UTF8))
				{
					streamWriter.Write(cmdArgs);
					streamWriter.Flush();
				}
			}
			finally
			{
				fileStream.Close();
			}
			return string.Concat(new string[]
			{
				"/noconfig ",
				this.FullPathsOption,
				"@\"",
				text,
				"\""
			});
		}

		// Token: 0x0600001C RID: 28 RVA: 0x00002944 File Offset: 0x00000B44
		private static string JoinStringArray(string[] sa, string separator)
		{
			if (sa == null || sa.Length == 0)
			{
				return string.Empty;
			}
			if (sa.Length == 1)
			{
				return "\"" + sa[0] + "\"";
			}
			StringBuilder stringBuilder = new StringBuilder();
			for (int i = 0; i < sa.Length - 1; i++)
			{
				stringBuilder.Append("\"");
				stringBuilder.Append(sa[i]);
				stringBuilder.Append("\"");
				stringBuilder.Append(separator);
			}
			stringBuilder.Append("\"");
			stringBuilder.Append(sa[sa.Length - 1]);
			stringBuilder.Append("\"");
			return stringBuilder.ToString();
		}

		// Token: 0x04000005 RID: 5
		private readonly CodeDomProvider _codeDomProvider;

		// Token: 0x04000006 RID: 6
		private readonly ICompilerSettings _compilerSettings;

		// Token: 0x04000007 RID: 7
		private string _compilerFullPath;

		// Token: 0x04000008 RID: 8
		private const string CLR_PROFILING_SETTING = "COR_ENABLE_PROFILING";

		// Token: 0x04000009 RID: 9
		private const string DISABLE_PROFILING = "0";
	}
}
