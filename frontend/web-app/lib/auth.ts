import { NextAuthOptions } from "next-auth";
import DuendeIdentityServer6 from "next-auth/providers/duende-identity-server6";

// ID_URL is what the browser uses. When the server reaches identity over a different
// address (e.g. inside a cluster), set ID_URL_INTERNAL: discovery and token calls use it,
// while the browser is still redirected to ID_URL for login.
const publicIdUrl = process.env.ID_URL;
const internalIdUrl = process.env.ID_URL_INTERNAL;

export const authOptions: NextAuthOptions = {
  session: {
    strategy: "jwt",
  },
  providers: [
    DuendeIdentityServer6({
      id: "id-server",
      clientId: "nextApp",
      clientSecret: process.env.CLIENT_SECRET!,
      issuer: publicIdUrl,
      ...(internalIdUrl && {
        wellKnown: `${internalIdUrl}/.well-known/openid-configuration`,
      }),
      authorization: {
        ...(internalIdUrl && { url: `${publicIdUrl}/connect/authorize` }),
        params: { scope: "openid profile auctionApp" },
      },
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
