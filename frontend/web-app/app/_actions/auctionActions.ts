"use server";

import { revalidatePath } from "next/cache";
import { notFound } from "next/navigation";
import { FieldValues } from "react-hook-form";
import { apiFetch } from "~/lib/apiFetch";
import type { Auction, PagedResult } from "~/types";

export async function getListings(
  query: string
): Promise<PagedResult<Auction>> {
  return await apiFetch.get(`search${query}`);
}

export async function createAuction(data: FieldValues) {
  return await apiFetch.post("auctions", data);
}
export async function getDetailedViewData(id: string): Promise<Auction> {
  const res = await apiFetch.get(`auctions/${id}`);
  if (res.error?.status === 404 || res.error?.status === 400) notFound();
  if (res.error) {
    throw new Error(`Could not load auction ${id}: ${res.error.status}`);
  }
  return res;
}
export async function updateAuction(data: FieldValues, id: string) {
  const res = await apiFetch.put(`auctions/${id}`, data);
  revalidatePath(`/auctions/${id}`);
  return res;
}
export async function deleteAuction(id: string) {
  const res = await apiFetch.del(`auctions/${id}`);
  revalidatePath(`/auctions/${id}`);
  return res;
}

// TESTING DEV
export async function updateAuctionTest() {
  const data = {
    mileage: Math.floor(Math.random() * 100000) + 1,
  };

  return await apiFetch.put(
    "auctions/6a5011a1-fe1f-47df-9a32-b5346b289391",
    data
  );
}
