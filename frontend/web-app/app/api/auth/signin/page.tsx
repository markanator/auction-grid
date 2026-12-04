import React from "react";
import EmptyFilter from "~/components/EmptyFilterResults";

type Props = {
  searchParams: Promise<{ callbackUrl?: string }>;
};

export default async function Page({ searchParams }: Props) {
  const { callbackUrl } = await searchParams;
  return (
    <EmptyFilter
      title="You need to be logged in to do that"
      subtitle="Please click below to sign in"
      showLogin
      callbackUrl={callbackUrl ?? "/"}
    />
  );
}
