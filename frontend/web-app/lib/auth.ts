import { NextAuthOptions } from "next-auth";
import DuendeIdentityServer6 from "next-auth/providers/duende-identity-server6";

// ID_URL is what the browser uses. When the server reaches identity over a different
// address (e.g. inside a cluster), also set ID_URL_INTERNAL and ID_ISSUER. Discovery is then
// skipped: the browser is sent to ID_URL for login, while token, userinfo and JWKS calls go
// to ID_URL_INTERNAL. ID_ISSUER must equal the issuer identity puts in its tokens.
const publicIdUrl = process.env.ID_URL;
const internalIdUrl = process.env.ID_URL_INTERNAL;

const splitHorizon = internalIdUrl
  ? {
      issuer: process.env.ID_ISSUER ?? publicIdUrl,
      wellKnown: undefined,
      authorization: {
        url: `${publicIdUrl}/connect/authorize`,
        params: { scope: "openid profile auctionApp" },
      },
      token: `${internalIdUrl}/connect/token`,
      userinfo: `${internalIdUrl}/connect/userinfo`,
      jwks_endpoint: `${internalIdUrl}/.well-known/openid-configuration/jwks`,
    }
  : {
      issuer: publicIdUrl,
      authorization: { params: { scope: "openid profile auctionApp" } },
    };

export const authOptions: NextAuthOptions = {
  session: {
    strategy: "jwt",
  },
  providers: [
    DuendeIdentityServer6({
      id: "id-server",
      clientId: "nextApp",
      clientSecret: process.env.CLIENT_SECRET!,
      ...splitHorizon,
      idToken: true,
    }),
  ],
  callbacks: {
    async jwt({ token, profile, account }) {
      if (profile) {
        token.username = profile.username;
      }
      if (account) {
        token.access_token = account.access_token;
      }
      return token;
    },
    async session({ session, token }) {
      if (token) {
        session.user.username = token.username;
      }
      return session;
    },
  },
};
