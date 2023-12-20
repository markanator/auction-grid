"use client";
import { Label, TextInput } from "flowbite-react";
import { Search } from "lucide-react";
import { usePathname } from "next/navigation";
import { useRouter } from "next/navigation";
import { useParamsStore } from "~/hooks/useParamsStore";

export default function SearchInput() {
  const router = useRouter();
  const pathname = usePathname();

  const searchValue = useParamsStore((state) => state.searchValue);

  const setParams = useParamsStore((state) => state.setParams);
  const setSearchValue = useParamsStore((state) => state.setSearchValue);

  const handleInputChange = (event: any) => {
    setSearchValue(event.target.value);
  };

  const handleSearch = () => {
    if (pathname !== "/") router.push("/");
    setParams({ searchTerm: searchValue });
  };

  return (
    <div className="flex w-full max-w-[400px] items-center justify-center">
      <TextInput
        onKeyDown={(e: any) => {
          if (e.key === "Enter") handleSearch();
        }}
        value={searchValue}
        onChange={handleInputChange}
        id="searchTerm"
        name="searchTerm"
        type="text"
        placeholder="Search for cars by make, model or color"
        className="w-full"
        // @ts-expect-error
        icon={Search}
      />
    </div>
  );
}
