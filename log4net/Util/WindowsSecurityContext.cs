using System;
using System.Runtime.InteropServices;
using System.Security;
using System.Security.Permissions;
using System.Security.Principal;
using log4net.Core;

namespace log4net.Util
{
	// Token: 0x02000117 RID: 279
	public class WindowsSecurityContext : log4net.Core.SecurityContext, IOptionHandler
	{
		// Token: 0x170001BA RID: 442
		// (get) Token: 0x06000821 RID: 2081 RVA: 0x00020594 File Offset: 0x0001E794
		// (set) Token: 0x06000822 RID: 2082 RVA: 0x000205AC File Offset: 0x0001E7AC
		public WindowsSecurityContext.ImpersonationMode Credentials
		{
			get
			{
				return this.m_impersonationMode;
			}
			set
			{
				this.m_impersonationMode = value;
			}
		}

		// Token: 0x170001BB RID: 443
		// (get) Token: 0x06000823 RID: 2083 RVA: 0x000205B8 File Offset: 0x0001E7B8
		// (set) Token: 0x06000824 RID: 2084 RVA: 0x000205D0 File Offset: 0x0001E7D0
		public string UserName
		{
			get
			{
				return this.m_userName;
			}
			set
			{
				this.m_userName = value;
			}
		}

		// Token: 0x170001BC RID: 444
		// (get) Token: 0x06000825 RID: 2085 RVA: 0x000205DC File Offset: 0x0001E7DC
		// (set) Token: 0x06000826 RID: 2086 RVA: 0x000205F4 File Offset: 0x0001E7F4
		public string DomainName
		{
			get
			{
				return this.m_domainName;
			}
			set
			{
				this.m_domainName = value;
			}
		}

		// Token: 0x170001BD RID: 445
		// (set) Token: 0x06000827 RID: 2087 RVA: 0x000205FE File Offset: 0x0001E7FE
		public string Password
		{
			set
			{
				this.m_password = value;
			}
		}

		// Token: 0x06000828 RID: 2088 RVA: 0x00020608 File Offset: 0x0001E808
		public void ActivateOptions()
		{
			if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.User)
			{
				if (this.m_userName == null)
				{
					throw new ArgumentNullException("m_userName");
				}
				if (this.m_domainName == null)
				{
					throw new ArgumentNullException("m_domainName");
				}
				if (this.m_password == null)
				{
					throw new ArgumentNullException("m_password");
				}
				this.m_identity = WindowsSecurityContext.LogonUser(this.m_userName, this.m_domainName, this.m_password);
			}
		}

		// Token: 0x06000829 RID: 2089 RVA: 0x00020698 File Offset: 0x0001E898
		public override IDisposable Impersonate(object state)
		{
			if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.User)
			{
				if (this.m_identity != null)
				{
					return new WindowsSecurityContext.DisposableImpersonationContext(this.m_identity.Impersonate());
				}
			}
			else if (this.m_impersonationMode == WindowsSecurityContext.ImpersonationMode.Process)
			{
				return new WindowsSecurityContext.DisposableImpersonationContext(WindowsIdentity.Impersonate(IntPtr.Zero));
			}
			return null;
		}

		// Token: 0x0600082A RID: 2090 RVA: 0x00020704 File Offset: 0x0001E904
		[SecuritySafeCritical]
		[SecurityPermission(SecurityAction.Demand, UnmanagedCode = true)]
		private static WindowsIdentity LogonUser(string userName, string domainName, string password)
		{
			IntPtr zero = IntPtr.Zero;
			if (!WindowsSecurityContext.LogonUser(userName, domainName, password, 2, 0, ref zero))
			{
				NativeError lastError = NativeError.GetLastError();
				throw new Exception(string.Concat(new string[]
				{
					"Failed to LogonUser [",
					userName,
					"] in Domain [",
					domainName,
					"]. Error: ",
					lastError.ToString()
				}));
			}
			IntPtr zero2 = IntPtr.Zero;
			if (!WindowsSecurityContext.DuplicateToken(zero, 2, ref zero2))
			{
				NativeError lastError = NativeError.GetLastError();
				if (zero != IntPtr.Zero)
				{
					WindowsSecurityContext.CloseHandle(zero);
				}
				throw new Exception("Failed to DuplicateToken after LogonUser. Error: " + lastError.ToString());
			}
			WindowsIdentity result = new WindowsIdentity(zero2);
			if (zero2 != IntPtr.Zero)
			{
				WindowsSecurityContext.CloseHandle(zero2);
			}
			if (zero != IntPtr.Zero)
			{
				WindowsSecurityContext.CloseHandle(zero);
			}
			return result;
		}

		// Token: 0x0600082B RID: 2091
		[DllImport("advapi32.dll", SetLastError = true)]
		private static extern bool LogonUser(string lpszUsername, string lpszDomain, string lpszPassword, int dwLogonType, int dwLogonProvider, ref IntPtr phToken);

		// Token: 0x0600082C RID: 2092
		[DllImport("kernel32.dll", CharSet = CharSet.Auto)]
		private static extern bool CloseHandle(IntPtr handle);

		// Token: 0x0600082D RID: 2093
		[DllImport("advapi32.dll", CharSet = CharSet.Auto, SetLastError = true)]
		private static extern bool DuplicateToken(IntPtr ExistingTokenHandle, int SECURITY_IMPERSONATION_LEVEL, ref IntPtr DuplicateTokenHandle);

		// Token: 0x040002FC RID: 764
		private WindowsSecurityContext.ImpersonationMode m_impersonationMode = WindowsSecurityContext.ImpersonationMode.User;

		// Token: 0x040002FD RID: 765
		private string m_userName;

		// Token: 0x040002FE RID: 766
		private string m_domainName = Environment.MachineName;

		// Token: 0x040002FF RID: 767
		private string m_password;

		// Token: 0x04000300 RID: 768
		private WindowsIdentity m_identity;

		// Token: 0x02000118 RID: 280
		public enum ImpersonationMode
		{
			// Token: 0x04000302 RID: 770
			User,
			// Token: 0x04000303 RID: 771
			Process
		}

		// Token: 0x02000119 RID: 281
		private sealed class DisposableImpersonationContext : IDisposable
		{
			// Token: 0x0600082E RID: 2094 RVA: 0x0002080C File Offset: 0x0001EA0C
			public DisposableImpersonationContext(WindowsImpersonationContext impersonationContext)
			{
				this.m_impersonationContext = impersonationContext;
			}

			// Token: 0x0600082F RID: 2095 RVA: 0x0002081E File Offset: 0x0001EA1E
			public void Dispose()
			{
				this.m_impersonationContext.Undo();
			}

			// Token: 0x04000304 RID: 772
			private readonly WindowsImpersonationContext m_impersonationContext;
		}
	}
}
