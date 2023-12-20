"use client";

import React, { useEffect } from "react";
import { Button } from "flowbite-react";
import { zodResolver } from "@hookform/resolvers/zod";
import { useForm } from "react-hook-form";
import { usePathname, useRouter } from "next/navigation";
import { toast } from "react-hot-toast";
import { z } from "zod";
import { Auction } from "~/types";
import Input from "../forms/Input";
import DateInput from "../forms/DateInput";
import { createAuction, updateAuction } from "~/app/_actions/auctionActions";

const AddSchema = z.object({
  make: z.string().min(1, "Required"),
  model: z.string().min(1, "Required"),
  color: z.string().min(1, "Required"),
  year: z.coerce.number().min(1, "Required"),
  mileage: z.coerce.number().min(1, "Required"),
  reservePrice: z.coerce.number().min(0, "Required").nonnegative(),
  auctionEnd: z.coerce.date().min(new Date(), "Must be in the future"),
  imageUrl: z.string().min(1, "Required"),
});
const EditSchema = z.object({
  make: z.string().min(1, "Required"),
  model: z.string().min(1, "Required"),
  color: z.string().min(1, "Required"),
  year: z.coerce.number().min(1, "Required"),
  mileage: z.coerce.number().min(1, "Required"),
});

type Props = {
  auction?: Auction;
};

function AuctionForm({ auction }: Props) {
  const router = useRouter();
  const pathname = usePathname();

  const isNewAuction = pathname === "/auctions/new";
  const formSchema = isNewAuction ? AddSchema : EditSchema;

  const {
    control,
    handleSubmit,
    setFocus,
    reset,
    formState: { isSubmitting, isValid },
  } = useForm({
    resolver: zodResolver(formSchema),
    mode: "onTouched",
  });

  useEffect(() => {
    if (auction) {
      const { make, model, color, mileage, year } = auction;
      reset({ make, model, color, mileage, year });
    }
    setFocus("make");
  }, [setFocus, reset, auction]);

  const handleAddEditForm = handleSubmit(async (data) => {
    try {
      let id = "";
      let res;
      if (isNewAuction) {
        res = await createAuction(data);
        id = res.id;
      } else {
        if (auction) {
          res = await updateAuction(data, auction.id);
          id = auction.id;
        }
      }
      if (res.error) {
        throw res.error;
      }
      toast.success("Auction saved successfully");
      router.push(`/auctions/${id}`);
    } catch (error: any) {
      toast.error(error.status + " " + error.message);
    }
  });

  return (
    <form className="flex flex-col mt-3" onSubmit={handleAddEditForm}>
      <Input label="Make" name="make" control={control} />
      <Input label="Model" name="model" control={control} />
      <Input label="Color" name="color" control={control} />

      <div className="grid grid-cols-2 gap-3">
        <Input label="Year" name="year" control={control} type="number" />
        <Input label="Mileage" name="mileage" control={control} type="number" />
      </div>

      {isNewAuction && (
        <>
          <Input label="Image URL" name="imageUrl" control={control} />

          <div className="grid grid-cols-2 gap-3">
            <Input
              label="Reserve Price (enter 0 if no reserve)"
              name="reservePrice"
              control={control}
              type="number"
            />
            <DateInput
              label="Auction end date/time"
              name="auctionEnd"
              control={control}
              dateFormat="dd MMMM yyyy h:mm a"
              showTimeSelect
            />
          </div>
        </>
      )}

      <div className="flex justify-between">
        <Button outline color="gray">
          Cancel
        </Button>
        <Button
          isProcessing={isSubmitting}
          disabled={!isValid}
          type="submit"
          outline
          color="success"
        >
          Submit
        </Button>
      </div>
    </form>
  );
}

export default AuctionForm;
