"use client";

import React, { useState } from "react";
import { Button, Spinner } from "flowbite-react";
import { updateAuctionTest } from "../_actions/auctionActions";

export default function AuthTest() {
  const [loading, setLoading] = useState(false);
  const [result, setResult] = useState<any>();

  function handleMockUpdate() {
    setResult(undefined);
    setLoading(true);
    updateAuctionTest()
      .then((res) => setResult(res))
      .finally(() => setLoading(false));
  }

  return (
    <div className="flex items-center gap-4">
      <Button outline disabled={loading} onClick={handleMockUpdate}>
        {loading && <Spinner size="sm" className="mr-2" />}
        Test auth
      </Button>
      <div>{JSON.stringify(result, null, 2)}</div>
    </div>
  );
}
