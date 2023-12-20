import React from "react";

type Props = {
  params: {
    id: string;
  };
};

function EditAuctionPage({ params }: Props) {
  return <div>EditAuctionPage :: {params.id}</div>;
}

export default EditAuctionPage;
