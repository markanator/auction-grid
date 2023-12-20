import { Button } from "flowbite-react";
import { Edit } from "lucide-react";
import Link from "next/link";

type Props = {
  id: string;
};

export default function EditButton({ id }: Props) {
  return (
    <Link href={`/auctions/${id}/edit`}>
      <Button outline size="xs">
        <Edit size={14} className="mr-1" />
        Edit
      </Button>
    </Link>
  );
}
