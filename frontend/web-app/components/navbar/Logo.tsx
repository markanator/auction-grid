"use client";
import { CarFront } from "lucide-react";
import { usePathname } from "next/navigation";
import { useRouter } from "next/navigation";
import React from "react";
import { useParamsStore } from "~/hooks/useParamsStore";

function Logo() {
  const router = useRouter();
  const pathname = usePathname();
  const reset = useParamsStore((state) => state.reset);

  function handleReset() {
    if (pathname !== "/") router.push("/");
    reset();
  }

  return (
    <div
      onClick={handleReset}
      className="flex items-center gap-2 text-3xl font-semibold text-red-500 cursor-pointer"
    >
      <CarFront />
      <div>Car Auctions</div>
    </div>
  );
}

export default Logo;
