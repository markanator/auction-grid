"use server";

import { NextApiRequest } from "next";
import { getServerSession } from "next-auth";
import { getToken } from "next-auth/jwt";
import { cookies, headers } from "next/headers";
import { authOptions } from "~/lib/auth";

export async function getSession() {
  return await getServerSession(authOptions);
}

export async function getCurrentUser() {
  try {
    const session = await getSession();
    if (!session) return null;
    return session.user;
  } catch (error) {
    return null;
  }
}

export async function getAppToken() {
  const headersList = await headers();
  const cookieStore = await cookies();
  const req = {
    headers: Object.fromEntries(headersList),
    cookies: Object.fromEntries(
      cookieStore.getAll().map((c) => [c.name, c.value])
    ),
  } as NextApiRequest;

  return await getToken({ req });
}
