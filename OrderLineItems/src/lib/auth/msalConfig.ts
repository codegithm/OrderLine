import {
  Configuration,
  LogLevel,
  PublicClientApplication,
} from "@azure/msal-browser";

const clientId = process.env.NEXT_PUBLIC_AZURE_AD_CLIENT_ID || "";
const tenantId = process.env.NEXT_PUBLIC_AZURE_AD_TENANT_ID || "";
const redirectUri =
  process.env.NEXT_PUBLIC_AZURE_AD_REDIRECT_URI || "http://localhost:3000";

export const msalConfig: Configuration = {
  auth: {
    clientId,
    authority: `https://login.microsoftonline.com/${tenantId}`,
    redirectUri,
    postLogoutRedirectUri: redirectUri,
    navigateToLoginRequestUrl: true,
  },
  cache: {
    cacheLocation: "localStorage",
    storeAuthStateInCookie: true,
  },
  system: {
    loggerOptions: {
      loggerCallback: (level, message, containsPii) => {
        if (containsPii) return;
        switch (level) {
          case LogLevel.Error:
            console.error(message);
            break;
          case LogLevel.Warning:
            console.warn(message);
            break;
          case LogLevel.Info:
            console.info(message);
            break;
          case LogLevel.Verbose:
            console.debug(message);
            break;
        }
      },
      logLevel: LogLevel.Warning,
    },
  },
};

// API scope from environment
const apiScope = process.env.NEXT_PUBLIC_API_SCOPE;

// Login request - include API scope to get access token during login
export const loginRequest = {
  scopes: apiScope
    ? ["openid", "profile", "email", apiScope]
    : ["openid", "profile", "email"],
};

// API token request - use this when calling your backend API
export const apiTokenRequest = {
  scopes: apiScope ? [apiScope] : ["openid", "profile", "email"],
};

// Create MSAL instance
export const msalInstance = new PublicClientApplication(msalConfig);

// Account selection logic
export const getActiveAccount = () => {
  const accounts = msalInstance.getAllAccounts();
  if (accounts.length === 0) {
    return null;
  }
  // If there's only one account, use it
  if (accounts.length === 1) {
    return accounts[0];
  }
  // Otherwise, try to get the active account
  const activeAccount = msalInstance.getActiveAccount();
  if (activeAccount) {
    return activeAccount;
  }
  // Default to first account
  return accounts[0];
};

// Initialize MSAL
export const initializeMsal = async () => {
  try {
    await msalInstance.initialize();
    // Handle redirect promise after page load
    const response = await msalInstance.handleRedirectPromise();
    if (response) {
      msalInstance.setActiveAccount(response.account);
    } else {
      const account = getActiveAccount();
      if (account) {
        msalInstance.setActiveAccount(account);
      }
    }
  } catch (error) {
    console.error("MSAL initialization error:", error);
  }
};
