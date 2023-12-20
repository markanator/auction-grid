"use server";
import type { Auction, PagedResult } from "~/types";
import { getAppToken } from "./authActions";

export async function getListings(
  query: string
): Promise<PagedResult<Auction>> {
  const res = await fetch(`http://localhost:6001/search${query}`);
  if (!res.ok) {
    throw new Error("Failed to fetch listings");
  }
  const data = await res.json();
  return data;
}

// TESTING DEV
export async function updateAuctionTest() {
  const data = {
    mileage: Math.floor(Math.random() * 100000) + 1,
  };
  const token = await getAppToken();

  const res = await fetch(
    "http://localhost:6001/auctions/6a5011a1-fe1f-47df-9a32-b5346b289391",
    {
      method: "PUT",
      headers: {
        "Content-Type": "application/json",
        Authorization: `Bearer ${token?.access_token}`,
      },
      body: JSON.stringify(data),
    }
  );
  if (!res.ok) return { status: res.status, message: res.statusText };
  return res.statusText;
}
