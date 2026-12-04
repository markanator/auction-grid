import React from "react";
import { getDetailedViewData } from "~/app/_actions/auctionActions";
import { getCurrentUser } from "~/app/_actions/authActions";
import Heading from "~/components/Heading";
import CarImage from "~/components/auctions/CarImage";
import CountDownTimer from "~/components/auctions/CountDownTimer";
import DeleteButton from "~/components/auctions/details/DeleteButton";
import EditButton from "~/components/auctions/details/EditButton";
import DetailedSpecs from "~/components/auctions/details/Specs";

type Props = {
  params: Promise<{
    id: string;
  }>;
};

async function AuctionDetailsPage({ params }: Props) {
  const { id } = await params;
  const user = await getCurrentUser();
  const auctionDetails = await getDetailedViewData(id);

  return (
    <div>
      <div className="flex justify-between">
        <div className="flex items-center gap-3">
          <Heading title={`${auctionDetails.make} ${auctionDetails.model}`} />
          {user?.username === auctionDetails.seller && (
            <>
              <EditButton id={auctionDetails.id} />
              <DeleteButton id={auctionDetails.id} />
            </>
          )}
        </div>

        <div className="flex gap-3">
          <h3 className="text-2xl font-semibold">Time remaining:</h3>
          <CountDownTimer auctionEnd={auctionDetails.auctionEnd} />
        </div>
      </div>

      <div className="grid grid-cols-2 gap-6 mt-3">
        <div className="w-full bg-gray-200 relative aspect-[16/10] *:absolute *:inset-0 *:h-full *:w-full rounded-lg overflow-hidden">
          <CarImage imageUrl={auctionDetails.imageUrl} />
        </div>

        {/* <BidList user={user} auction={data} /> */}
      </div>

      <div className="mt-3 grid grid-cols-1 rounded-lg">
        <DetailedSpecs auction={auctionDetails} />
      </div>
    </div>
  );
}

export default AuctionDetailsPage;
