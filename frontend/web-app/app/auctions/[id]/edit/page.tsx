import React from "react";
import { getDetailedViewData } from "~/app/_actions/auctionActions";
import Heading from "~/components/Heading";
import AuctionForm from "~/components/auctions/AuctionForm";

type Props = {
  params: Promise<{
    id: string;
  }>;
};

async function EditAuctionPage({ params }: Props) {
  const { id } = await params;
  const data = await getDetailedViewData(id);
  return (
    <div className="mx-auto max-w-[75%] shadow-lg p-10 bg-white rounded-lg">
      <Heading
        title="Update your auction"
        subtitle="Please update the details of your car"
      />
      <AuctionForm auction={data} />
    </div>
  );
}

export default EditAuctionPage;
