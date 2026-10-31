import Image from "next/image";
import Link from "next/link";
import React from "react";
import { Auction } from "~/types";
import CountDownTimer from "./CountDownTimer";
import CarImage from "./CarImage";

type Props = {
  auction: Auction;
};

function AuctionCard({ auction }: Props) {
  return (
    <Link href={`/auctions/${auction.id}`} className="group">
      <div className="w-full bg-gray-200 relative aspect-[16/10] *:absolute *:inset-0 *:h-full *:w-full rounded-lg overflow-hidden">
        <div>
          <CarImage imageUrl={auction?.imageUrl} />
          <div className="absolute bottom-2 left-2">
            <CountDownTimer auctionEnd={auction.auctionEnd} />
          </div>
          <div className="absolute top-2 right-2">$2,000.00</div>
        </div>
      </div>
      <div className="flex justify-between items-center mt-4">
        <h3 className="text-gray-700">
          {auction.make} {auction.model}
        </h3>
        <p className="font-semibold text-sm">{auction.year}</p>
      </div>
    </Link>
  );
}

export default AuctionCard;
