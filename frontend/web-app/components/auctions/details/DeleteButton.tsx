"use client";

import { deleteAuction } from "~/app/_actions/auctionActions";
import { Button, Spinner } from "flowbite-react";
import { useRouter } from "next/navigation";
import React, { useState } from "react";
import { toast } from "react-hot-toast";
import { Trash2 } from "lucide-react";

type Props = {
  id: string;
};

export default function DeleteButton({ id }: Props) {
  const [loading, setLoading] = useState(false);
  const router = useRouter();

  function doDelete() {
    setLoading(true);
    deleteAuction(id)
      .then((res) => {
        if (res.error) throw res.error;
        router.push("/");
      })
      .catch((error) => {
        toast.error(error.status + " " + error.message);
      })
      .finally(() => setLoading(false));
  }

  return (
    <Button color="red" size="xs" disabled={loading} onClick={doDelete}>
      {loading && <Spinner size="xs" className="mr-1" />}
      <Trash2 size={14} className="mr-1" />
      Delete
    </Button>
  );
}
