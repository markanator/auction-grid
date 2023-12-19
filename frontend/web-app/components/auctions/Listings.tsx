import React from "react";
import { Auction } from "~/types";
import AuctionCard from "./AuctionCard";

type Props = {};

async function getListings() {
  const res = await fetch("http://localhost:6001/search");
  if (!res.ok) {
    throw new Error("Failed to fetch listings");
  }
  const data = await res.json();
  return data as { results: Auction[]; pageCount: number; totalCount: number };
}

async function Listings({}: Props) {
  const data = await getListings();
  return (
    <div className="grid grid-cols-4 gap-6">
      {!!data?.results?.length &&
        data.results?.map((listing: any) => (
          <AuctionCard key={listing.id} auction={listing} />
        ))}
    </div>
  );
}

export default Listings;
