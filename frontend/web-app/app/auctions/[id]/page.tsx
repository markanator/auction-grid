import React from "react";

type Props = {
  params: {
    id: string;
  };
};

function AuctionDetailsPage({ params }: Props) {
  return <div>AuctionDetailsPage:: {params.id}</div>;
}

export default AuctionDetailsPage;
