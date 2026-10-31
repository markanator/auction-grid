import { HelperText, Label, TextInput } from "flowbite-react";
import React from "react";
import {
  FieldPath,
  FieldValues,
  UseControllerProps,
  useController,
} from "react-hook-form";

type Props<TFieldValues extends FieldValues, TTransformed> = {
  label: string;
  type?: string;
  showLabel?: boolean;
} & UseControllerProps<TFieldValues, FieldPath<TFieldValues>, TTransformed>;

function Input<TFieldValues extends FieldValues, TTransformed = TFieldValues>(
  props: Props<TFieldValues, TTransformed>,
) {
  const { fieldState, field } = useController({
    ...props,
    defaultValue: "" as any,
  });

  return (
    <div className="mb-3">
      {props.showLabel && (
        <div className="mb-2 block">
          <Label htmlFor={field.name}>{props.label}</Label>
        </div>
      )}
      <TextInput
        {...props}
        {...field}
        type={props.type || "text"}
        placeholder={props.label}
        color={
          fieldState.error
            ? "failure"
            : !fieldState.isDirty
              ? "gray"
              : "success"
        }
      />
      {fieldState.error && (
        <HelperText color="failure">{fieldState.error.message}</HelperText>
      )}
    </div>
  );
}

export default Input;
