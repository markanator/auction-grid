"use client";
import React, { useEffect, useState } from "react";
import { Auction, PagedResult } from "~/types";
import AuctionCard from "./AuctionCard";
import AppPagination from "../AppPagination";
import { getListings } from "~/app/_actions/auctionActions";
import Filters from "./Filters";
import { useParamsStore } from "~/hooks/useParamsStore";
import { useShallow } from "zustand/react/shallow";
import qs from "query-string";
import EmptyFilter from "../EmptyFilterResults";

type Props = {};

function Listings({}: Props) {
  const [data, setData] = useState<PagedResult<Auction>>();
  const params = useParamsStore(
    useShallow((state) => ({
      pageNumber: state.pageNumber,
      pageSize: state.pageSize,
      searchTerm: state.searchTerm,
      orderBy: state.orderBy,
      filterBy: state.filterBy,
      seller: state.seller,
      winner: state.winner,
    }))
  );
  const setParams = useParamsStore((state) => state.setParams);
  const url = qs.stringifyUrl({ url: "", query: params });

  const setCurrentPage = (page: number) => {
    setParams({ pageNumber: page });
  };

  useEffect(() => {
    getListings(url).then((res) => {
      setData(res);
    });
  }, [url]);

  if (!data) return <div>Loading...</div>;

  return (
    <>
      <Filters />
      {data.totalCount === 0 ? (
        <EmptyFilter showReset />
      ) : (
        <>
          <div className="grid grid-cols-4 gap-6">
            {!!data?.results?.length &&
              data?.results?.map((listing) => (
                <AuctionCard key={listing.id} auction={listing} />
              ))}
          </div>
          <div className="flex justify-center mt-4">
            <AppPagination
              currentPage={params.pageNumber}
              totalPages={data.pageCount}
              onPageChange={setCurrentPage}
            />
          </div>
        </>
      )}
    </>
  );
}

export default Listings;
